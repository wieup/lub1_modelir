namespace ModelingLab1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.txtLambda = new System.Windows.Forms.TextBox();
            this.btnResearchBins = new System.Windows.Forms.Button();
            this.txtSampleSize = new System.Windows.Forms.TextBox();
            this.txtBins = new System.Windows.Forms.TextBox();
            this.txtAlpha = new System.Windows.Forms.TextBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnResearchN = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvSample = new System.Windows.Forms.DataGridView();
            this.chartHistogram = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartPearson = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblExpMeanValue = new System.Windows.Forms.Label();
            this.lblExpVarianceValue = new System.Windows.Forms.Label();
            this.lblExpStdValue = new System.Windows.Forms.Label();
            this.lblTheoMeanValue = new System.Windows.Forms.Label();
            this.lblTheoVarianceValue = new System.Windows.Forms.Label();
            this.lblTheoStdValue = new System.Windows.Forms.Label();
            this.lblDValue = new System.Windows.Forms.Label();
            this.lblKValue = new System.Windows.Forms.Label();
            this.txtKolmogorov = new System.Windows.Forms.TextBox();
            this.txtResearch = new System.Windows.Forms.TextBox();
            this.lblLambda = new System.Windows.Forms.Label();
            this.lblSampleSize = new System.Windows.Forms.Label();
            this.lblBins = new System.Windows.Forms.Label();
            this.lblAlpha = new System.Windows.Forms.Label();
            this.lblExpMeanTitle = new System.Windows.Forms.Label();
            this.lblExpVarianceTitle = new System.Windows.Forms.Label();
            this.lblExpStdTitle = new System.Windows.Forms.Label();
            this.lblTheoMeanTitle = new System.Windows.Forms.Label();
            this.lblTheoVarianceTitle = new System.Windows.Forms.Label();
            this.lblTheoStdTitle = new System.Windows.Forms.Label();
            this.lblDTitle = new System.Windows.Forms.Label();
            this.lblKTitle = new System.Windows.Forms.Label();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.grpKolmogorov = new System.Windows.Forms.GroupBox();
            this.grpResearch = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSample)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistogram)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPearson)).BeginInit();
            this.grpInput.SuspendLayout();
            this.grpStats.SuspendLayout();
            this.grpKolmogorov.SuspendLayout();
            this.grpResearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtLambda
            // 
            this.txtLambda.Location = new System.Drawing.Point(60, 33);
            this.txtLambda.Margin = new System.Windows.Forms.Padding(4);
            this.txtLambda.Name = "txtLambda";
            this.txtLambda.Size = new System.Drawing.Size(79, 22);
            this.txtLambda.TabIndex = 1;
            this.txtLambda.Text = "1,0";
            // 
            // btnResearchBins
            // 
            this.btnResearchBins.BackColor = System.Drawing.Color.LightPink;
            this.btnResearchBins.Location = new System.Drawing.Point(480, 74);
            this.btnResearchBins.Margin = new System.Windows.Forms.Padding(4);
            this.btnResearchBins.Name = "btnResearchBins";
            this.btnResearchBins.Size = new System.Drawing.Size(133, 37);
            this.btnResearchBins.TabIndex = 11;
            this.btnResearchBins.Text = "Иссл. bins";
            this.btnResearchBins.UseVisualStyleBackColor = false;
            this.btnResearchBins.Click += new System.EventHandler(this.btnResearchBins_Click);
            // 
            // txtSampleSize
            // 
            this.txtSampleSize.Location = new System.Drawing.Point(204, 33);
            this.txtSampleSize.Margin = new System.Windows.Forms.Padding(4);
            this.txtSampleSize.Name = "txtSampleSize";
            this.txtSampleSize.Size = new System.Drawing.Size(79, 22);
            this.txtSampleSize.TabIndex = 3;
            this.txtSampleSize.Text = "1000";
            // 
            // txtBins
            // 
            this.txtBins.Location = new System.Drawing.Point(373, 33);
            this.txtBins.Margin = new System.Windows.Forms.Padding(4);
            this.txtBins.Name = "txtBins";
            this.txtBins.Size = new System.Drawing.Size(79, 22);
            this.txtBins.TabIndex = 5;
            this.txtBins.Text = "20";
            // 
            // txtAlpha
            // 
            this.txtAlpha.Location = new System.Drawing.Point(511, 33);
            this.txtAlpha.Margin = new System.Windows.Forms.Padding(4);
            this.txtAlpha.Name = "txtAlpha";
            this.txtAlpha.Size = new System.Drawing.Size(79, 22);
            this.txtAlpha.TabIndex = 7;
            this.txtAlpha.Text = "0,05";
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.LightGreen;
            this.btnGenerate.Location = new System.Drawing.Point(13, 74);
            this.btnGenerate.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(133, 37);
            this.btnGenerate.TabIndex = 8;
            this.btnGenerate.Text = "Сгенерировать";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnResearchN
            // 
            this.btnResearchN.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnResearchN.Location = new System.Drawing.Point(160, 74);
            this.btnResearchN.Margin = new System.Windows.Forms.Padding(4);
            this.btnResearchN.Name = "btnResearchN";
            this.btnResearchN.Size = new System.Drawing.Size(133, 37);
            this.btnResearchN.TabIndex = 10;
            this.btnResearchN.Text = "Исследовать";
            this.btnResearchN.UseVisualStyleBackColor = false;
            this.btnResearchN.Click += new System.EventHandler(this.btnResearchN_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.LightGray;
            this.btnClear.Location = new System.Drawing.Point(333, 74);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(133, 37);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvSample
            // 
            this.dgvSample.AllowUserToAddRows = false;
            this.dgvSample.AllowUserToDeleteRows = false;
            this.dgvSample.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSample.Location = new System.Drawing.Point(16, 172);
            this.dgvSample.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSample.Name = "dgvSample";
            this.dgvSample.ReadOnly = true;
            this.dgvSample.RowHeadersVisible = false;
            this.dgvSample.RowHeadersWidth = 51;
            this.dgvSample.Size = new System.Drawing.Size(533, 308);
            this.dgvSample.TabIndex = 1;
            // 
            // chartHistogram
            // 
            chartArea1.Name = "ChartArea1";
            this.chartHistogram.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartHistogram.Legends.Add(legend1);
            this.chartHistogram.Location = new System.Drawing.Point(678, 15);
            this.chartHistogram.Margin = new System.Windows.Forms.Padding(4);
            this.chartHistogram.Name = "chartHistogram";
            this.chartHistogram.Size = new System.Drawing.Size(420, 288);
            this.chartHistogram.TabIndex = 2;
            this.chartHistogram.Text = "chart1";
            // 
            // chartPearson
            // 
            chartArea2.Name = "ChartArea2";
            this.chartPearson.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend2";
            this.chartPearson.Legends.Add(legend2);
            this.chartPearson.Location = new System.Drawing.Point(1173, 15);
            this.chartPearson.Margin = new System.Windows.Forms.Padding(4);
            this.chartPearson.Name = "chartPearson";
            this.chartPearson.Size = new System.Drawing.Size(409, 288);
            this.chartPearson.TabIndex = 6;
            this.chartPearson.Text = "chartPearson";
            // 
            // lblExpMeanValue
            // 
            this.lblExpMeanValue.AutoSize = true;
            this.lblExpMeanValue.Location = new System.Drawing.Point(187, 31);
            this.lblExpMeanValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpMeanValue.Name = "lblExpMeanValue";
            this.lblExpMeanValue.Size = new System.Drawing.Size(11, 16);
            this.lblExpMeanValue.TabIndex = 6;
            this.lblExpMeanValue.Text = "-";
            // 
            // lblExpVarianceValue
            // 
            this.lblExpVarianceValue.AutoSize = true;
            this.lblExpVarianceValue.Location = new System.Drawing.Point(187, 62);
            this.lblExpVarianceValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpVarianceValue.Name = "lblExpVarianceValue";
            this.lblExpVarianceValue.Size = new System.Drawing.Size(11, 16);
            this.lblExpVarianceValue.TabIndex = 7;
            this.lblExpVarianceValue.Text = "-";
            // 
            // lblExpStdValue
            // 
            this.lblExpStdValue.AutoSize = true;
            this.lblExpStdValue.Location = new System.Drawing.Point(187, 92);
            this.lblExpStdValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpStdValue.Name = "lblExpStdValue";
            this.lblExpStdValue.Size = new System.Drawing.Size(11, 16);
            this.lblExpStdValue.TabIndex = 8;
            this.lblExpStdValue.Text = "-";
            // 
            // lblTheoMeanValue
            // 
            this.lblTheoMeanValue.AutoSize = true;
            this.lblTheoMeanValue.Location = new System.Drawing.Point(533, 31);
            this.lblTheoMeanValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTheoMeanValue.Name = "lblTheoMeanValue";
            this.lblTheoMeanValue.Size = new System.Drawing.Size(11, 16);
            this.lblTheoMeanValue.TabIndex = 9;
            this.lblTheoMeanValue.Text = "-";
            // 
            // lblTheoVarianceValue
            // 
            this.lblTheoVarianceValue.AutoSize = true;
            this.lblTheoVarianceValue.Location = new System.Drawing.Point(533, 62);
            this.lblTheoVarianceValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTheoVarianceValue.Name = "lblTheoVarianceValue";
            this.lblTheoVarianceValue.Size = new System.Drawing.Size(11, 16);
            this.lblTheoVarianceValue.TabIndex = 10;
            this.lblTheoVarianceValue.Text = "-";
            // 
            // lblTheoStdValue
            // 
            this.lblTheoStdValue.AutoSize = true;
            this.lblTheoStdValue.Location = new System.Drawing.Point(533, 92);
            this.lblTheoStdValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTheoStdValue.Name = "lblTheoStdValue";
            this.lblTheoStdValue.Size = new System.Drawing.Size(11, 16);
            this.lblTheoStdValue.TabIndex = 11;
            this.lblTheoStdValue.Text = "-";
            // 
            // lblDValue
            // 
            this.lblDValue.AutoSize = true;
            this.lblDValue.Location = new System.Drawing.Point(160, 31);
            this.lblDValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDValue.Name = "lblDValue";
            this.lblDValue.Size = new System.Drawing.Size(11, 16);
            this.lblDValue.TabIndex = 2;
            this.lblDValue.Text = "-";
            // 
            // lblKValue
            // 
            this.lblKValue.AutoSize = true;
            this.lblKValue.Location = new System.Drawing.Point(160, 62);
            this.lblKValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKValue.Name = "lblKValue";
            this.lblKValue.Size = new System.Drawing.Size(11, 16);
            this.lblKValue.TabIndex = 3;
            this.lblKValue.Text = "-";
            // 
            // txtKolmogorov
            // 
            this.txtKolmogorov.Location = new System.Drawing.Point(13, 98);
            this.txtKolmogorov.Margin = new System.Windows.Forms.Padding(4);
            this.txtKolmogorov.Multiline = true;
            this.txtKolmogorov.Name = "txtKolmogorov";
            this.txtKolmogorov.ReadOnly = true;
            this.txtKolmogorov.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKolmogorov.Size = new System.Drawing.Size(372, 122);
            this.txtKolmogorov.TabIndex = 4;
            // 
            // txtResearch
            // 
            this.txtResearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtResearch.Location = new System.Drawing.Point(4, 19);
            this.txtResearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtResearch.Multiline = true;
            this.txtResearch.Name = "txtResearch";
            this.txtResearch.ReadOnly = true;
            this.txtResearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResearch.Size = new System.Drawing.Size(405, 235);
            this.txtResearch.TabIndex = 0;
            // 
            // lblLambda
            // 
            this.lblLambda.AutoSize = true;
            this.lblLambda.Location = new System.Drawing.Point(27, 37);
            this.lblLambda.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLambda.Name = "lblLambda";
            this.lblLambda.Size = new System.Drawing.Size(25, 16);
            this.lblLambda.TabIndex = 0;
            this.lblLambda.Text = "λ =";
            // 
            // lblSampleSize
            // 
            this.lblSampleSize.AutoSize = true;
            this.lblSampleSize.Location = new System.Drawing.Point(173, 37);
            this.lblSampleSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSampleSize.Name = "lblSampleSize";
            this.lblSampleSize.Size = new System.Drawing.Size(24, 16);
            this.lblSampleSize.TabIndex = 2;
            this.lblSampleSize.Text = "n =";
            // 
            // lblBins
            // 
            this.lblBins.AutoSize = true;
            this.lblBins.Location = new System.Drawing.Point(320, 37);
            this.lblBins.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBins.Name = "lblBins";
            this.lblBins.Size = new System.Drawing.Size(42, 16);
            this.lblBins.TabIndex = 4;
            this.lblBins.Text = "bins =";
            // 
            // lblAlpha
            // 
            this.lblAlpha.AutoSize = true;
            this.lblAlpha.Location = new System.Drawing.Point(480, 37);
            this.lblAlpha.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAlpha.Name = "lblAlpha";
            this.lblAlpha.Size = new System.Drawing.Size(24, 16);
            this.lblAlpha.TabIndex = 6;
            this.lblAlpha.Text = "α =";
            // 
            // lblExpMeanTitle
            // 
            this.lblExpMeanTitle.AutoSize = true;
            this.lblExpMeanTitle.Location = new System.Drawing.Point(13, 31);
            this.lblExpMeanTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpMeanTitle.Name = "lblExpMeanTitle";
            this.lblExpMeanTitle.Size = new System.Drawing.Size(104, 16);
            this.lblExpMeanTitle.TabIndex = 0;
            this.lblExpMeanTitle.Text = "Эксперим. M* =";
            // 
            // lblExpVarianceTitle
            // 
            this.lblExpVarianceTitle.AutoSize = true;
            this.lblExpVarianceTitle.Location = new System.Drawing.Point(13, 62);
            this.lblExpVarianceTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpVarianceTitle.Name = "lblExpVarianceTitle";
            this.lblExpVarianceTitle.Size = new System.Drawing.Size(103, 16);
            this.lblExpVarianceTitle.TabIndex = 1;
            this.lblExpVarianceTitle.Text = "Эксперим. D* =";
            // 
            // lblExpStdTitle
            // 
            this.lblExpStdTitle.AutoSize = true;
            this.lblExpStdTitle.Location = new System.Drawing.Point(13, 92);
            this.lblExpStdTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpStdTitle.Name = "lblExpStdTitle";
            this.lblExpStdTitle.Size = new System.Drawing.Size(101, 16);
            this.lblExpStdTitle.TabIndex = 2;
            this.lblExpStdTitle.Text = "Эксперим. σ* =";
            // 
            // lblTheoMeanTitle
            // 
            this.lblTheoMeanTitle.AutoSize = true;
            this.lblTheoMeanTitle.Location = new System.Drawing.Point(373, 31);
            this.lblTheoMeanTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTheoMeanTitle.Name = "lblTheoMeanTitle";
            this.lblTheoMeanTitle.Size = new System.Drawing.Size(67, 16);
            this.lblTheoMeanTitle.TabIndex = 3;
            this.lblTheoMeanTitle.Text = "Теор. M =";
            // 
            // lblTheoVarianceTitle
            // 
            this.lblTheoVarianceTitle.AutoSize = true;
            this.lblTheoVarianceTitle.Location = new System.Drawing.Point(373, 62);
            this.lblTheoVarianceTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTheoVarianceTitle.Name = "lblTheoVarianceTitle";
            this.lblTheoVarianceTitle.Size = new System.Drawing.Size(66, 16);
            this.lblTheoVarianceTitle.TabIndex = 4;
            this.lblTheoVarianceTitle.Text = "Теор. D =";
            // 
            // lblTheoStdTitle
            // 
            this.lblTheoStdTitle.AutoSize = true;
            this.lblTheoStdTitle.Location = new System.Drawing.Point(373, 92);
            this.lblTheoStdTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTheoStdTitle.Name = "lblTheoStdTitle";
            this.lblTheoStdTitle.Size = new System.Drawing.Size(64, 16);
            this.lblTheoStdTitle.TabIndex = 5;
            this.lblTheoStdTitle.Text = "Теор. σ =";
            // 
            // lblDTitle
            // 
            this.lblDTitle.AutoSize = true;
            this.lblDTitle.Location = new System.Drawing.Point(13, 31);
            this.lblDTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDTitle.Name = "lblDTitle";
            this.lblDTitle.Size = new System.Drawing.Size(27, 16);
            this.lblDTitle.TabIndex = 0;
            this.lblDTitle.Text = "D =";
            // 
            // lblKTitle
            // 
            this.lblKTitle.AutoSize = true;
            this.lblKTitle.Location = new System.Drawing.Point(13, 62);
            this.lblKTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKTitle.Name = "lblKTitle";
            this.lblKTitle.Size = new System.Drawing.Size(65, 16);
            this.lblKTitle.TabIndex = 1;
            this.lblKTitle.Text = "K = D·√n =";
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.txtAlpha);
            this.grpInput.Controls.Add(this.btnResearchBins);
            this.grpInput.Controls.Add(this.lblAlpha);
            this.grpInput.Controls.Add(this.btnResearchN);
            this.grpInput.Controls.Add(this.btnClear);
            this.grpInput.Controls.Add(this.btnGenerate);
            this.grpInput.Controls.Add(this.txtBins);
            this.grpInput.Controls.Add(this.lblBins);
            this.grpInput.Controls.Add(this.txtSampleSize);
            this.grpInput.Controls.Add(this.lblSampleSize);
            this.grpInput.Controls.Add(this.txtLambda);
            this.grpInput.Controls.Add(this.lblLambda);
            this.grpInput.Location = new System.Drawing.Point(16, 15);
            this.grpInput.Margin = new System.Windows.Forms.Padding(4);
            this.grpInput.Name = "grpInput";
            this.grpInput.Padding = new System.Windows.Forms.Padding(4);
            this.grpInput.Size = new System.Drawing.Size(667, 129);
            this.grpInput.TabIndex = 0;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Входные параметры";
            // 
            // grpStats
            // 
            this.grpStats.Controls.Add(this.lblTheoStdValue);
            this.grpStats.Controls.Add(this.lblTheoVarianceValue);
            this.grpStats.Controls.Add(this.lblTheoMeanValue);
            this.grpStats.Controls.Add(this.lblExpStdValue);
            this.grpStats.Controls.Add(this.lblExpVarianceValue);
            this.grpStats.Controls.Add(this.lblExpMeanValue);
            this.grpStats.Controls.Add(this.lblTheoStdTitle);
            this.grpStats.Controls.Add(this.lblTheoVarianceTitle);
            this.grpStats.Controls.Add(this.lblTheoMeanTitle);
            this.grpStats.Controls.Add(this.lblExpStdTitle);
            this.grpStats.Controls.Add(this.lblExpVarianceTitle);
            this.grpStats.Controls.Add(this.lblExpMeanTitle);
            this.grpStats.Location = new System.Drawing.Point(16, 492);
            this.grpStats.Margin = new System.Windows.Forms.Padding(4);
            this.grpStats.Name = "grpStats";
            this.grpStats.Padding = new System.Windows.Forms.Padding(4);
            this.grpStats.Size = new System.Drawing.Size(733, 135);
            this.grpStats.TabIndex = 3;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "Статистические характеристики";
            // 
            // grpKolmogorov
            // 
            this.grpKolmogorov.Controls.Add(this.txtKolmogorov);
            this.grpKolmogorov.Controls.Add(this.lblKValue);
            this.grpKolmogorov.Controls.Add(this.lblDValue);
            this.grpKolmogorov.Controls.Add(this.lblKTitle);
            this.grpKolmogorov.Controls.Add(this.lblDTitle);
            this.grpKolmogorov.Location = new System.Drawing.Point(760, 492);
            this.grpKolmogorov.Margin = new System.Windows.Forms.Padding(4);
            this.grpKolmogorov.Name = "grpKolmogorov";
            this.grpKolmogorov.Padding = new System.Windows.Forms.Padding(4);
            this.grpKolmogorov.Size = new System.Drawing.Size(400, 246);
            this.grpKolmogorov.TabIndex = 4;
            this.grpKolmogorov.TabStop = false;
            this.grpKolmogorov.Text = "Критерий Колмогорова";
            // 
            // grpResearch
            // 
            this.grpResearch.Controls.Add(this.txtResearch);
            this.grpResearch.Location = new System.Drawing.Point(1173, 492);
            this.grpResearch.Margin = new System.Windows.Forms.Padding(4);
            this.grpResearch.Name = "grpResearch";
            this.grpResearch.Padding = new System.Windows.Forms.Padding(4);
            this.grpResearch.Size = new System.Drawing.Size(413, 258);
            this.grpResearch.TabIndex = 5;
            this.grpResearch.TabStop = false;
            this.grpResearch.Text = "Исследование";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1600, 763);
            this.Controls.Add(this.grpResearch);
            this.Controls.Add(this.grpKolmogorov);
            this.Controls.Add(this.grpStats);
            this.Controls.Add(this.chartHistogram);
            this.Controls.Add(this.chartPearson);
            this.Controls.Add(this.dgvSample);
            this.Controls.Add(this.grpInput);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Моделирование: экспоненциальное распределение";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSample)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistogram)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPearson)).EndInit();
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpStats.ResumeLayout(false);
            this.grpStats.PerformLayout();
            this.grpKolmogorov.ResumeLayout(false);
            this.grpKolmogorov.PerformLayout();
            this.grpResearch.ResumeLayout(false);
            this.grpResearch.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Button btnResearchBins;
        private System.Windows.Forms.Label lblLambda;
        private System.Windows.Forms.TextBox txtLambda;
        private System.Windows.Forms.TextBox txtBins;
        private System.Windows.Forms.Label lblBins;
        private System.Windows.Forms.TextBox txtSampleSize;
        private System.Windows.Forms.Label lblSampleSize;
        private System.Windows.Forms.Button btnResearchN;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.TextBox txtAlpha;
        private System.Windows.Forms.Label lblAlpha;
        private System.Windows.Forms.DataGridView dgvSample;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHistogram;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPearson;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.Label lblExpMeanTitle;
        private System.Windows.Forms.Label lblExpVarianceTitle;
        private System.Windows.Forms.Label lblExpStdTitle;
        private System.Windows.Forms.Label lblTheoStdTitle;
        private System.Windows.Forms.Label lblTheoVarianceTitle;
        private System.Windows.Forms.Label lblTheoMeanTitle;
        private System.Windows.Forms.Label lblTheoStdValue;
        private System.Windows.Forms.Label lblTheoVarianceValue;
        private System.Windows.Forms.Label lblTheoMeanValue;
        private System.Windows.Forms.Label lblExpStdValue;
        private System.Windows.Forms.Label lblExpVarianceValue;
        private System.Windows.Forms.Label lblExpMeanValue;
        private System.Windows.Forms.GroupBox grpKolmogorov;
        private System.Windows.Forms.TextBox txtKolmogorov;
        private System.Windows.Forms.Label lblKValue;
        private System.Windows.Forms.Label lblDValue;
        private System.Windows.Forms.Label lblKTitle;
        private System.Windows.Forms.Label lblDTitle;
        private System.Windows.Forms.GroupBox grpResearch;
        private System.Windows.Forms.TextBox txtResearch;
    }
}