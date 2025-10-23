$(function () {
    function formatDate(date) {
        let year = date.getFullYear();
        let month = String(date.getMonth() + 1).padStart(2, '0');
        let day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
    }

    function getInitialDate() {
        let storedDate = localStorage.getItem('selectedDate');
        let today = new Date();
        let formattedToday = formatDate(today);

        if (storedDate) {
            let storedDateObj = new Date(storedDate);
            if (formatDate(storedDateObj) === formattedToday) {
                return storedDateObj;
            }
        }
        localStorage.setItem('selectedDate', today.toISOString());
        return today;
    }

    function onDateChange(newDate) {
        let selectedDate = new Date(newDate);
        if (!isNaN(selectedDate)) {
            localStorage.setItem('selectedDate', selectedDate.toISOString());
            loadThongKe(selectedDate);
        } else {
            console.error('Invalid date:', newDate);
        }
    }

    $(document).ready(function () {
        $('#dateInput').on('change', function () {
            let newDate = $(this).val();
            onDateChange(newDate);
        });

        let initialDate = getInitialDate();
        $('#dateInput').val(formatDate(initialDate));
        loadThongKe(initialDate);
    });


    function loadThongKe(date) {
        let formattedDate = formatDate(date);
        let startDate = new Date(date);
        let endDate = new Date(startDate);
        endDate.setDate(startDate.getDate() - 7);
        let formattedEndDate = formatDate(endDate);

        //NGOẠI TRÚ

        $.ajax({
            url: `/api/NgoaiTruApi/ThongKeNgoaiTru/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let labels = [];
                let valuesActual = [];
                let valuesTotal = [];

                // Xử lý dữ liệu từ API
                data.forEach((item) => {
                    if (item.hienThiPhanTram !== 0) {
                        labels.push(item.tenThongKe);
                        let [actual, total] = item.giaTri.split('/').map(Number);
                        valuesActual.push(actual);
                        valuesTotal.push(total);
                    }
                });

                // Xóa biểu đồ cũ nếu tồn tại
                $('#pieChart1').remove();

                // Thêm canvas mới cho biểu đồ cột
                $('#chartContainer1').append('<canvas id="pieChart1" width="800" height="400"></canvas>');

                // Vẽ biểu đồ cột mới
                var ctx = document.getElementById('pieChart1').getContext('2d');
                new Chart(ctx, {
                    type: 'bar',
                    data: {
                        labels: labels,
                        datasets: [{
                            label: 'Đăng Ký',
                            data: valuesTotal,
                            backgroundColor: 'rgb(54, 162, 235)',
                            borderColor: 'hsl(220, 50%, 50%)',
                            borderWidth: 2
                        },
                        {
                            label: 'Đã Khám',
                            data: valuesActual,
                            backgroundColor: 'hsl(0, 70%, 70%)',
                            borderColor: 'hsl(0, 50%, 50%)',
                            borderWidth: 2
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: {
                                position: 'left',
                                labels: {
                                    font: {
                                        size: 14,
                                        weight: 'bold'
                                    }
                                }
                            },
                            tooltip: {
                                enabled: false // Tắt hover
                            },
                            labels: {
                                render: 'value',
                                fontColor: '#000',
                                fontStyle: 'bold'
                            },
                            datalabels: {
                                anchor: 'end',
                                align: 'top',
                                formatter: function (value, context) {
                                    let actual = valuesActual[context.dataIndex];
                                    let total = valuesTotal[context.dataIndex];
                                    return `${actual}/${total}`;
                                },
                                font: {
                                    size: 14,
                                    weight: 'bold'
                                },
                                color: '#000'
                            }
                        },
                        scales: {
                            x: {
                                stacked: true,
                                ticks: {
                                    font: {
                                        size: 14,
                                        weight: 'bold'
                                    }
                                }
                            },
                            y: {
                                stacked: true,
                                beginAtZero: true,
                                ticks: {
                                    font: {
                                        size: 14,
                                        weight: 'bold'
                                    }
                                }
                            }
                        }
                    }
                });
            },
            error: function (xhr, status, error) {
                console.error('Lỗi:', status, error);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/ThongKeNgoaiTru/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let labels = [];
                let percentages = [];

                // Xử lý dữ liệu từ API
                data.forEach((item) => {
                    if (item.hienThiPhanTram === 0) {
                        labels.push(item.tenThongKe);
                        percentages.push(item.phanTram);
                    }
                });

                // Xóa biểu đồ cũ nếu tồn tại
                $('#pieChart2').remove();

                // Thêm canvas mới cho biểu đồ tròn
                $('#chartContainer2').append('<canvas id="pieChart2" width="400" height="400"></canvas>');

                // Vẽ biểu đồ tròn mới
                var ctx = document.getElementById('pieChart2').getContext('2d');
                new Chart(ctx, {
                    type: 'pie', // Chỉnh sửa thành 'pie' để vẽ biểu đồ hình tròn
                    data: {
                        labels: labels,
                        datasets: [{
                            data: percentages,
                            backgroundColor: labels.map((label, index) => `hsl(${index * 40}, 70%, 70%)`),
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: {
                                position: 'top',
                            },
                            labels: {
                                render: 'percentage',
                                fontColor: '#000',
                                fontStyle: 'bold',
                            }
                        }
                    }
                });
            },
            error: function (xhr, status, error) {
                console.error('Lỗi:', status, error);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/BenhNhanTheoPhongKham/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let labels = [];
                let soLuongData = [];
                let tongDangKyData = [];

                data.forEach(item => {
                    labels.push(item.tenphongkham);
                    soLuongData.push(item.soLuong);
                    tongDangKyData.push(item.tongDangKy);
                });

                // Xóa biểu đồ cũ nếu tồn tại
                // Loại bỏ canvas cũ nếu tồn tại và thêm canvas mới
                $('#barChart1').remove(); // Xóa phần tử canvas cũ
                $('#barChart1Container').append('<canvas id="barChart1" style="min-height: 250px; height: 250px; max-height: 250px; max-width: 100%;"></canvas>'); // Thêm canvas mới
                var ctx = $('#barChart1').get(0).getContext('2d'); // Lấy ngữ cảnh 2D của canvas mới

                new Chart(ctx, {
                    type: 'bar',
                    data: {
                        labels: labels,
                        datasets: [{
                            label: 'Đã Khám',
                            data: soLuongData,
                            backgroundColor: 'rgb(54, 162, 235)',
                            borderColor: 'hsl(220, 50%, 50%)',
                            borderWidth: 2
                        },
                        {
                            label: 'Đăng Ký',
                            data: tongDangKyData,
                            backgroundColor: 'hsl(0, 70%, 70%)',
                            borderColor: 'hsl(0, 50%, 50%)',
                            borderWidth: 2
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            labels: {
                                render: 'value', // Render labels with 'value' property
                                fontColor: '#000',
                                fontStyle: 'bold',
                                position: 'outside' // Display labels outside the bar
                            }
                        },
                        scales: {
                            x: {
                                stacked: true,
                                ticks: {
                                    font: {
                                        size: 14,
                                        weight: 'bold'
                                    }
                                }
                            },
                            y: {
                                stacked: true,
                                beginAtZero: true,
                                ticks: {
                                    font: {
                                        size: 14,
                                        weight: 'bold'
                                    }
                                }
                            }
                        }
                    }
                });
            },
            error: function (xhr, status, error) {
                console.error('Lỗi:', status, error);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/TongTienCaoNhat/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let tableBody = '';
                data.forEach((item, index) => {
                    tableBody += `
                        <tr>
                            <td>${item.hoTenBacSi}</td>
                            <td>${item.hoTenBenhNhan}</td>
                            <td>${item.tongTien.toLocaleString('vi-VN', { style: 'currency', currency: 'VND' })}</td>
                        </tr>
                    `;
                });
                $('#TongTienCaoNhat').html(tableBody);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/ThuocKeTP/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let tableBody = '';
                data.forEach((item, index) => {
                    tableBody += `
                        <tr>
                            <td>${item.tenThuoc}</td>
                            <td>${item.soLuongKe}</td>
                        </tr>
                    `;
                });
                $('#ThuocKeTP').html(tableBody);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/ThuocKeBH/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let tableBody = '';
                data.forEach((item, index) => {
                    tableBody += `
                        <tr>
                            <td>${item.tenThuoc}</td>
                            <td>${item.soLuongKe}</td>
                        </tr>
                    `;
                });
                $('#ThuocKeBH').html(tableBody);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/SoLuotKeTP/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let tableBody = '';
                data.forEach((item, index) => {
                    tableBody += `
                        <tr>
                            <td>${item.tenThuoc}</td>
                            <td>${item.soLuotKe}</td>
                            <td>${item.tyLe.toFixed(2)}</td>
                        </tr>
                    `;
                });
                $('#LuotKeTP').html(tableBody);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/SoLuotKeBH/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let tableBody = '';
                data.forEach((item, index) => {
                    tableBody += `
                        <tr>
                            <td>${item.tenThuoc}</td>
                            <td>${item.soLuotKe}</td>
                            <td>${item.tyLe.toFixed(2)}</td>
                        </tr>
                    `;
                });
                $('#LuotKeBH').html(tableBody);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/ICD/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let tableBody = '';
                data.forEach((item, index) => {
                    tableBody += `
                        <tr>
                            <td>${item.maicD10}</td>
                            <td>${item.vviet}</td>
                            <td>${item.soLuong}</td>
                        </tr>
                    `;
                });
                $('#ICD').html(tableBody);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/ToaNhieuNhat/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let tableBody = '';
                data.forEach((item, index) => {
                    tableBody += `
                        <tr>
                            <td>${item.hoTenNguoiDung}</td>
                            <td>${item.soLuongToa}</td>
                            <td>${item.tongToaTP}</td>
                            <td>${item.tongToaBHYT}</td>
                        </tr>
                    `;
                });
                $('#ToaNhieuNhat').html(tableBody);
            }
        });

        $.ajax({
            url: `/api/NgoaiTruApi/TrenNamMon/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                allData = data;
                renderPage(1);
                createPaginationControls();
            }
        });

        //NỘI TRÚ

        $.ajax({
            url: `/api/NoiTruAPI/DieuTriTheoKhoa/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let labels = [];
                let soLuongData = [];

                data.forEach(item => {
                    labels.push(item.tenKhoaPhong);
                    soLuongData.push(item.soLuong);
                });

                // Xóa biểu đồ cũ nếu tồn tại
                $('#barChart3').remove();

                // Thêm canvas mới cho biểu đồ cột
                $('#barChart3Container').append('<canvas id="barChart3" width="800" height="400"></canvas>');

                // Vẽ biểu đồ cột mới
                var ctx = document.getElementById('barChart3').getContext('2d');
                new Chart(ctx, {
                    type: 'bar',
                    data: {
                        labels: labels,
                        datasets: [{
                            label: 'Số Lượng',
                            backgroundColor: 'rgba(60,141,188,0.9)',
                            borderColor: 'rgba(60,141,188,0.8)',
                            pointRadius: false,
                            pointColor: '#3b8bba',
                            pointStrokeColor: 'rgba(60,141,188,1)',
                            pointHighlightFill: '#fff',
                            pointHighlightStroke: 'rgba(60,141,188,1)',
                            data: soLuongData
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            labels: {
                                render: 'value',
                                fontColor: '#000',
                                fontStyle: 'bold',
                            }
                        }
                    }
                });
            },
            error: function (xhr, status, error) {
                console.error('Lỗi:', status, error);
            }
        });

        $.ajax({
            url: `/api/NoiTruApi/BieuDoCaMo/${formattedEndDate}/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let labels = [];
                let soLuongData1 = {};
                let soLuongData2 = {};
                let soLuongData3 = {};

                data.forEach(item => {
                    let formattedDate = new Date(item.t).toLocaleDateString('en-GB');

                    if (!labels.includes(formattedDate)) {
                        labels.push(formattedDate);
                        soLuongData1[formattedDate] = 0;
                        soLuongData2[formattedDate] = 0;
                        soLuongData3[formattedDate] = 0;
                    }

                    soLuongData1[formattedDate] += item.soLuong1;
                    soLuongData2[formattedDate] += item.soLuong2;
                    soLuongData3[formattedDate] += item.soLuong3;
                });

                let soLuongData1Array = labels.map(date => soLuongData1[date]);
                let soLuongData2Array = labels.map(date => soLuongData2[date]);
                let soLuongData3Array = labels.map(date => soLuongData3[date]);

                let tongSoLuong1 = soLuongData1Array.reduce((a, b) => a + b, 0);
                let tongSoLuong2 = soLuongData2Array.reduce((a, b) => a + b, 0);
                let tongSoLuong3 = soLuongData3Array.reduce((a, b) => a + b, 0);

                $('#keHoachThongSo').text(`Kế hoạch: ${tongSoLuong1}`);
                $('#capCuuThongSo').text(`Cấp cứu: ${tongSoLuong2}`);
                $('#yeuCauThongSo').text(`Yêu cầu: ${tongSoLuong3}`);

                var barChartData2 = {
                    labels: labels,
                    datasets: [
                        {
                            label: `Kế hoạch: ${tongSoLuong1}`,
                            backgroundColor: 'rgba(60,141,188,0.9)',
                            borderColor: 'rgba(60,141,188,0.8)',
                            data: soLuongData1Array
                        },
                        {
                            label: `Cấp cứu: ${tongSoLuong2}`,
                            backgroundColor: 'rgba(210, 214, 222, 1)',
                            borderColor: 'rgba(210, 214, 222, 1)',
                            data: soLuongData2Array
                        },
                        {
                            label: `Yêu cầu: ${tongSoLuong3}`,
                            backgroundColor: 'rgba(255, 159, 64, 0.9)',
                            borderColor: 'rgba(255, 159, 64, 0.8)',
                            data: soLuongData3Array
                        }
                    ]
                };

                var barChartOptions2 = {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        x: {
                            stacked: false,
                            ticks: {
                                autoSkip: false
                            }
                        },
                        y: {
                            stacked: false
                        }
                    },
                    plugins: {
                        labels: {
                            render: 'value',
                            fontColor: '#000',
                            fontStyle: 'bold'
                        }
                    }
                };

                $('#barChart2').remove(); // Xóa phần tử canvas cũ
                $('#barChart2Container').append('<canvas id="barChart2" width="400" height="400"></canvas>'); // Thêm canvas mới
                var barChartCanvas2 = $('#barChart2').get(0).getContext('2d'); // Lấy ngữ cảnh 2D của canvas mới

                new Chart(barChartCanvas2, {
                    type: 'bar',
                    data: barChartData2,
                    options: barChartOptions2
                });
            },
            error: function (xhr, status, error) {
                console.error('Lỗi:', status, error);
            }

        });

        $.ajax({
            url: `/api/NoiTruApi/ThongKeNoiTru/${formattedDate}`,
            method: 'GET',
            success: function (data) {
                let tableBody = '';
                data.forEach((item, index) => {
                    tableBody += `
                        <div class="col-lg-6 col-12">
                           <div class="small-box bg-primary">
                                <div class="inner">
                                    <h3>${item.giaTri}</h3>
                                    <p>${item.tenThongKe}</p>
                                </div>
                            </div>
                         </div>
                    `;
                });
                $('#logThongKeNoiTru').html(tableBody);
            }
        });
    }

    setInterval(function () {
        let today = new Date();
        if (formatDate(today) === formatDate(selectedDate)) {
            loadThongKe(today);
        } else {
            console.log(selectedDate);
            loadThongKe(selectedDate);
        }
    }, 60000);
    let selectedDate = getInitialDate();

    let allData = []; // Assuming this is populated with AJAX or data fetch
    const itemsPerPage = 9; // Example items per pge
    let currentPage = 1;

    function createPaginationControls() {
        const totalPages = Math.ceil(allData.length / itemsPerPage);
        let paginationControls = '';

        for (let i = 1; i <= totalPages; i++) {
            paginationControls += `<li onclick="renderPage(${i});"><a href="#">${i}</a></li>`;
        }


        $('#pagination').html(paginationControls);
    }

    function renderPage(page) {
        currentPage = page;
        let tableBody = '';
        let startIndex = (page - 1) * itemsPerPage;
        let endIndex = Math.min(startIndex + itemsPerPage, allData.length);

        for (let i = startIndex; i < endIndex; i++) {
            tableBody += `
                <tr>
                    <td>${allData[i].hoTenBacSi}</td>
                    <td>${allData[i].hoTenBenhNhan}</td>
                </tr>
            `;
        }

        $('#NamLoaiThuoc').html(tableBody);
    }



});