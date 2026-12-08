namespace CodedUITestProject1_lopanova
{
    using Microsoft.VisualStudio.TestTools.UITesting.WinControls;
    using Microsoft.VisualStudio.TestTools.UITesting.WpfControls;
    using System;
    using System.Collections.Generic;
    using System.CodeDom.Compiler;
    using Microsoft.VisualStudio.TestTools.UITest.Extension;
    using Microsoft.VisualStudio.TestTools.UITesting;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Keyboard = Microsoft.VisualStudio.TestTools.UITesting.Keyboard;
    using Mouse = Microsoft.VisualStudio.TestTools.UITesting.Mouse;
    using MouseButtons = System.Windows.Forms.MouseButtons;
    using System.Drawing;
    using System.Windows.Input;
    using System.Text.RegularExpressions;


    public partial class UIMap
    {
        public UIMap()
        {
            this.UIMainWindowWindow.UIStartButton.SearchProperties[WpfButton.PropertyNames.AutomationId] = "buttonA_lopanova";
        }
        /// <summary>
        /// SimpleAppTest_lopanova - Используйте "SimpleAppTest_lopanovaParams" для передачи параметров в этот метод.
        /// </summary>
        public void ModifiedSimpleAppTest_lopanova()
        {

            #region Variable Declarations
            WpfCheckBox uICheckBoxCheckBox = this.UIMainWindowWindow.UICheckBoxCheckBox;
            WpfButton uIStartButton = this.UIMainWindowWindow.UIStartButton;
            WinButton uIЗакрытьButton = this.UIMainWindowWindow1.UIЗакрытьButton;
            #endregion

            // Запуск "%OneDrive%\Рабочий стол\SimpleWPFApp_lopanova.exe"
            ApplicationUnderTest uIMainWindowWindow = ApplicationUnderTest.Launch(this.SimpleAppTest_lopanovaParams.UIMainWindowWindowExePath, this.SimpleAppTest_lopanovaParams.UIMainWindowWindowAlternateExePath);

            // Щелкните "CheckBox" флажок
            Mouse.Click(uICheckBoxCheckBox, new Point(8, 12));

            // Щелкните "Start" кнопка
            Mouse.Click(uIStartButton, new Point(55, 13));

            // Добавление ожидания активации CheckBox
            uICheckBoxCheckBox.WaitForControlEnabled();

            // Выбор "CheckBox" флажок
            uICheckBoxCheckBox.Checked = this.SimpleAppTest_lopanovaParams.UICheckBoxCheckBoxChecked;

            // Щелкните "Закрыть" кнопка
            Mouse.Click(uIЗакрытьButton, new Point(33, 4));
        }

        public virtual SimpleAppTest_lopanovaParams SimpleAppTest_lopanovaParams
        {
            get
            {
                if ((this.mSimpleAppTest_lopanovaParams == null))
                {
                    this.mSimpleAppTest_lopanovaParams = new SimpleAppTest_lopanovaParams();
                }
                return this.mSimpleAppTest_lopanovaParams;
            }
        }

        private SimpleAppTest_lopanovaParams mSimpleAppTest_lopanovaParams;
    }
    /// <summary>
    /// Параметры для передачи в "SimpleAppTest_lopanova"
    /// </summary>
    [GeneratedCode("Построитель кодированных тестов ИП", "16.0.32802.440")]
    public class SimpleAppTest_lopanovaParams
    {

        #region Fields
        /// <summary>
        /// Запуск "%OneDrive%\Рабочий стол\SimpleWPFApp_lopanova.exe"
        /// </summary>
        public string UIMainWindowWindowExePath = "C:\\Users\\teman\\OneDrive\\Рабочий стол\\SimpleWPFApp_lopanova.exe";

        /// <summary>
        /// Запуск "%OneDrive%\Рабочий стол\SimpleWPFApp_lopanova.exe"
        /// </summary>
        public string UIMainWindowWindowAlternateExePath = "%OneDrive%\\Рабочий стол\\SimpleWPFApp_lopanova.exe";

        /// <summary>
        /// Выбор "CheckBox" флажок
        /// </summary>
        public bool UICheckBoxCheckBoxChecked = true;
        #endregion
    }
}
