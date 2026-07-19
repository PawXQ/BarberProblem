using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BarberProblem.Contract.CustomerContract;

namespace BarberProblem.Test
{
    internal class BarberConcurrencyTester
    {
        private readonly ICustomerPresenter _presenter;

        public BarberConcurrencyTester(ICustomerPresenter presenter)
        {
            _presenter = presenter;
        }

        /// <summary>
        /// 執行併發情境模擬
        /// </summary>
        public async Task RunExtremeScenarioAsync()
        {
            Debug.WriteLine("=== 測試開始：理髮店開門 ===");

            // 1. 啟動理髮師的背景任務 (理髮師應該會進入睡眠狀態)
            _presenter.StartMission();
            await Task.Delay(500); // 稍微等待一下，讓 View 確實渲染出「睡覺中」

            Debug.WriteLine("=== 測試階段 1：顧客同時湧入 ===");

            // 假設你的等候椅數量設定為 5 張。
            // 我們刻意同時派出 8 位顧客，測試你的鎖 (Lock/Semaphore) 是否夠堅固。
            int totalCustomers = 8;
            List<Task> arrivalTasks = new List<Task>();

            for (int i = 0; i < totalCustomers; i++)
            {
                int customerId = i + 1;
                arrivalTasks.Add(Task.Run(() =>
                {
                    // 模擬多執行緒同時呼叫 AddCustomer
                    bool isAdmitted = _presenter.AddCustomer();
                    Debug.WriteLine($"[進門事件] 顧客 {customerId} 嘗試進入，結果: {(isAdmitted ? "成功接待" : "客滿離開 (Balking)")}");
                }));
            }

            // 等待所有顧客都嘗試進門完畢
            await Task.WhenAll(arrivalTasks);

            Debug.WriteLine("=== 測試階段 2：理髮師連續工作與叫號 ===");

            // 模擬理髮師完成工作後，連續叫號 (消耗等候區)
            // 觀察等候區名單 (RenderWaitCustomers) 是否會正確遞減，且不會引發錯誤
            for (int i = 0; i < 6; i++)
            {
                await Task.Delay(1500); // 模擬理髮花費的時間
                Debug.WriteLine($"[叫號事件] 理髮師呼叫下一位...");
                _presenter.FetchCustomer();
            }

            Debug.WriteLine("=== 測試結束 ===");
        }

        /// <summary>
        /// 情境 A：斷斷續續的客流 (測試理髮師的「睡眠與喚醒」切換邏輯)
        /// </summary>
        public async Task RunIntermittentScenarioAsync()
        {
            Debug.WriteLine("=== 情境 A：斷斷續續的客流 ===");

            _presenter.StartMission();
            await Task.Delay(500); // 確保理髮師初始為睡覺狀態

            for (int i = 1; i <= 3; i++)
            {
                Debug.WriteLine($"[進門事件] 顧客 {i} 進入空蕩蕩的理髮店...");
                _presenter.AddCustomer(); // 預期：喚醒理髮師並直接理髮

                // 刻意等待一段比理髮時間還要長的時間，確保理髮師會「理完髮 -> 發現沒人 -> 繼續睡覺」
                await Task.Delay(5000);

                Debug.WriteLine($"[叫號事件] 觸發檢查 (模擬理髮結束)");
                _presenter.FetchCustomer(); // 預期：理髮師切換回「睡覺」狀態

                await Task.Delay(1000); // 讓理髮師睡一下，再迎接下一個迴圈的客人
            }
            Debug.WriteLine("=== 情境 A 結束 ===");
        }

        /// <summary>
        /// 情境 B：無中生有的叫號 (測試空陣列防護與狀態鎖定)
        /// </summary>
        public async Task RunEmptyFetchScenarioAsync()
        {
            Debug.WriteLine("=== 情境 B：無中生有的叫號 ===");

            _presenter.StartMission();
            await Task.Delay(500);

            Debug.WriteLine("[叫號事件] 理髮師在沒有顧客的情況下，連續嘗試抓取顧客...");

            // 模擬背景執行緒或 Timer 失控，在沒人的時候狂叫號
            for (int i = 0; i < 5; i++)
            {
                _presenter.FetchCustomer();
                await Task.Delay(100);
            }

            Debug.WriteLine("[進門事件] 此時終於有一位顧客進門...");
            bool result = _presenter.AddCustomer();

            Debug.WriteLine("=== 情境 B 結束 ===");
        }

        /// <summary>
        /// 情境 C：生產者與消費者的激烈交鋒 (測試 UI 渲染與資料修改的衝突)
        /// </summary>
        public async Task RunProducerConsumerClashAsync()
        {
            Debug.WriteLine("=== 情境 C：生產者與消費者的激烈交鋒 ===");

            _presenter.StartMission();

            // 任務 1：模擬源源不絕的客人，每 100 毫秒來一位 (生產者)
            Task producerTask = Task.Run(async () =>
            {
                for (int i = 0; i < 20; i++)
                {
                    bool isAdmitted = _presenter.AddCustomer();
                    Debug.WriteLine($"[進門事件] 顧客 {i + 1} 嘗試進入，結果: {(isAdmitted ? "成功接待" : "客滿離開 (Balking)")}");
                    await Task.Delay(100);
                }
            });

            // 任務 2：模擬理髮師以極快的速度理髮並叫號，每 150 毫秒叫一位 (消費者)
            Task consumerTask = Task.Run(async () =>
            {
                for (int i = 0; i < 20; i++)
                {
                    _presenter.FetchCustomer();
                    await Task.Delay(150);
                }
            });

            await Task.WhenAll(producerTask, consumerTask);
            Debug.WriteLine("=== 情境 C 結束 ===");
        }
    }
}
