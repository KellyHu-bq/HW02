namespace _01_CrossRiver
{
    public partial class Form1 : Form
    {   // 1. 宣告變數
        private List<string> _leftList;
        private List<string> _rightList;
        // 1. 為已經宣告的常數賦值
        private const string farmer = "農夫";
        private const string wolf = "狼";
        private const string goat = "羊";
        private const string vegetable = "菜";

        public Form1()
        {   
            // 0. 初始化
            InitializeComponent();
            // 1. 創建list放東西
            CreateList();
            // 2. 設定單選模式
            SetSelectionMode();
            // 3. 設定資料更新狀態
            ChangeData();
            
        }

        private void CreateList()
        {   // 1. 創建左邊list，裡面裝農夫、狼、山羊和蔬菜
            _leftList = new List<string>
            {
                farmer, wolf, goat, vegetable
            };
            // 1. 創建右邊list，空的，之後可以放東西
            _rightList = new List<string>();
        }
        private void SetSelectionMode()
        {   // 2. 設訂單模式，SelectionMode是內建的enum
            listBox1.SelectionMode = SelectionMode.One;
            listBox2.SelectionMode = SelectionMode.One;
        }
        private void ChangeData()
        {   // 3. 當資料更新的時候要重整資料狀態
            listBox1.DataSource = null;
            listBox2.DataSource = null;
            listBox1.DataSource = _leftList;
            listBox2.DataSource = _rightList;
            // 4. 農夫的位置，只能在其中一邊(左邊或右邊)
            ToggleButton();
            // 5. 判斷與檢查結果
            CheckResult();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           // 若左邊被選擇的東西不是空的
            if (listBox1.SelectedItem != null)
            {   
                // 宣告被選擇的東西是字串，需要轉型是因為原本不確定內部資料的型態，所以一開始是object
                string item = (string)listBox1.SelectedItem;

                // 消除左邊資料 -->移動
                _leftList.Remove(item);

                // 增加右邊資料 -->移動
                _rightList.Add(item);

                // 如果被選擇的不是農夫，見下
                if (item != farmer)
                {
                    // 左邊消除農夫 -->移動
                    _leftList.Remove(farmer);

                    // 右邊增加農夫 -->移動
                    _rightList.Add(farmer);
                }

                // 3. 設定資料更新狀態
                ChangeData();
            }
            else
            {   // 沒有選擇，視窗彈出「請選擇要帶的人或物」
                MessageBox.Show("請選擇要帶的人或物");
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 若右邊被選擇的東西不是空的
            if (listBox2.SelectedItem != null)
            {
                // 宣告被選擇的東西是字串，需要轉型是因為原本不確定內部資料的型態，所以一開始是object
                string item = (string)listBox2.SelectedItem;

                // 增加左邊資料 -->移動
                _leftList.Add(item);

                // 消除右邊資料 -->移動
                _rightList.Remove(item);

                // 如果被選擇的不是農夫，見下
                if (item != farmer)
                {
                    // 左邊增加農夫 -->移動
                    _leftList.Add(farmer);

                    // 右邊消除農夫 -->移動
                    _rightList.Remove(farmer);
                }

                // 3. 設定資料更新狀態
                ChangeData();
            }
            else
            {   // 沒有選擇，視窗彈出「請選擇要帶的人或物」
                MessageBox.Show("請選擇要帶的人或物");
                return;
            }
        }


        private void CheckResult()
        {
            // 檢查成功，也就是左側清單沒東西
            if (_leftList.Count == 0)
            {
                MessageBox.Show("成功過關");
                UIEnabled(false, false);
                return;
            }

            // 檢查兩邊選單是否失敗
            FailTest(listBox1);
            FailTest(listBox2);
        }

        private void FailTest(ListBox listbox)
        {
            // 選單中有農夫一定沒事，就不檢查了
            if (listbox.Items.Contains(farmer))
            {
                return;
            }

            // 是否有羊、狼、菜
            bool hasGoat = listbox.Items.Contains(goat);
            bool hasWolf = listbox.Items.Contains(wolf);
            bool hasVegetable = listbox.Items.Contains(vegetable);

            // 有羊且至少有狼或菜之一就失敗
            if (hasGoat && (hasWolf || hasVegetable))
            {
                MessageBox.Show("失敗了");
                UIEnabled(false, false);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {   // 清空按鈕設定
            CreateList();
            ChangeData();
        }
        private void ToggleButton()
        {
            // 4. 如果農夫在左邊，就不會在右邊，也就是說農夫只能在其中一邊
            bool farmerAtLeft = _leftList.Contains(farmer);
            //傳入參數永遠都相反，後續見4-1.
            UIEnabled(farmerAtLeft, !farmerAtLeft);
        }

        private void UIEnabled(bool enabled1, bool enabled2)
        {
            //  4-1. 看農夫在哪一邊，就開放哪邊按鈕和視窗給予選擇
            button1.Enabled = enabled1;
            button2.Enabled = enabled2;
            listBox1.Enabled = enabled1;
            listBox2.Enabled = enabled2;
        }
    }
}
