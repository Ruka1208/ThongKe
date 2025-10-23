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

                $('#barChart1').remove(); 
                $('#barChart1Container').append('<canvas id="barChart1" style="min-height: 250px; height: 250px; max-height: 250px; max-width: 100%;"></canvas>'); // Thêm canvas mới
                var ctx = $('#barChart1').get(0).getContext('2d');

                new Chart(ctx, {
                    type: 'bar',
                    data: {
                        labels: labels,
                        datasets: [
                            {
                                label: 'Đăng Ký',
                                data: tongDangKyData,
                                backgroundColor: 'rgb(54, 162, 235)',
                                borderColor: 'hsl(220, 50%, 50%)',
                                borderWidth: 2
                            },
                            {
                                label: 'Đã Khám',
                                data: soLuongData,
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
                data.forEach((item) => {
                    tableBody += `
                <tr>
                    <td>${item.hoTenBacSi}</td>
                    <td><a href="#" class="view-pdf" data-idtoathuoc="${item.idtoathuoc}">${item.hoTenBenhNhan}</a></td>
                    <td>${item.tongTien.toLocaleString('vi-VN', { style: 'currency', currency: 'VND' })}</td>
                </tr>
            `;
                });
                $('#TongTienCaoNhat').html(tableBody);

                bindViewPdfClickEvent();
            },
            error: function (error) {
                console.error('Error fetching TongTienCaoNhat data:', error);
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
                bindViewPdfClickEvent();
            },
            error: function (error) {
                console.log("Error fetching data:", error);
            }
        });

        let allData = []; // This will be populated with AJAX or data fetch
        const itemsPerPage = 9; // Example items per page
        let currentPage = 1;

        function createPaginationControls() {
            const totalPages = Math.ceil(allData.length / itemsPerPage);
            let paginationControls = '';

            for (let i = 1; i <= totalPages; i++) {
                paginationControls += `<li class="page-item" data-page="${i}"><a class="page-link">${i}</a></li>`;
            }

            $('#pagination').html(paginationControls);
            bindViewPdfClickEvent();
        }

        $(document).on('click', '.page-item', function () {
            const page = $(this).data('page');
            renderPage(page);
            bindViewPdfClickEvent();
        });

        function renderPage(page) {
            currentPage = page;
            let tableBody = '';
            let startIndex = (page - 1) * itemsPerPage;
            let endIndex = Math.min(startIndex + itemsPerPage, allData.length);

            for (let i = startIndex; i < endIndex; i++) {
                tableBody += `
                <tr>
               
                    <td>${allData[i].hoTenBacSi}</td>
                      <td>
                        <a href="#" class="view-pdf" data-idtoathuoc="${allData[i].idtoathuoc}">${allData[i].hoTenBenhNhan}</a>
                      </td>
                </tr>
            `;

            }

            $('#tblHon5LoaiThuoc tbody').html(tableBody);
        }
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


    function fetchIdLuuTruKySo(idToaThuoc) {
        $.ajax({
            url: `/api/NgoaiTruApi/ToaThuoc/${idToaThuoc}`,
            method: 'GET',
            success: function (data) {

                data.forEach((item) => {
                    if (item.idLuuTruKySo !== "") {
                        const wcfToaThuocUrl = `/api/NgoaiTruApi/wcfToaThuoc/${item.idLuuTruKySo}`;
                        window.open(wcfToaThuocUrl, '_blank');
                    } else {
                        const wcfToaThuocUrl = `/api/NgoaiTruApi/wcfToaThuocChuaKy/MaHoSo=${item.maHoSo}&IDHOSOKHAMBENH=${item.idhosokhambenh}&IDTOATHUOC=${item.idtoathuoc}`;
                        window.open(wcfToaThuocUrl, '_blank');
                    }
                    console.log(wcfToaThuocUrl)
                    console.log()
                });
            },
            error: function (error) {
                console.error('Error fetching idLuuTruKySo:', error);
            }
        });
    }

    function bindViewPdfClickEvent() {
        $('.view-pdf').on('click', function (e) {
            e.preventDefault();
            const idToaThuoc = $(this).data('idtoathuoc');
            fetchIdLuuTruKySo(idToaThuoc);
        });
    }
});