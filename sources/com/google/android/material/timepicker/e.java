package com.google.android.material.timepicker;

import android.content.res.Resources;
import android.text.TextUtils;
import androidx.exifinterface.media.ExifInterface;
import com.google.android.material.chip.Chip;
import defpackage.j22;
import defpackage.m22;
import defpackage.n22;
import defpackage.pg1;
import defpackage.qh1;
import defpackage.s22;
import defpackage.t22;
import defpackage.yn;
import defpackage.zn;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e implements zn, t22, s22, yn, n22 {
    public static final String[] f = {"12", "1", ExifInterface.GPS_MEASUREMENT_2D, ExifInterface.GPS_MEASUREMENT_3D, "4", "5", "6", "7", "8", "9", "10", "11"};
    public static final String[] g = {"00", "1", ExifInterface.GPS_MEASUREMENT_2D, ExifInterface.GPS_MEASUREMENT_3D, "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23"};
    public static final String[] h = {"00", "5", "10", "15", "20", "25", "30", "35", "40", "45", "50", "55"};
    public final TimePickerView a;
    public final j22 b;
    public float c;
    public float d;
    public boolean e = false;

    public e(TimePickerView timePickerView, j22 j22Var) {
        this.a = timePickerView;
        this.b = j22Var;
        if (j22Var.c == 0) {
            timePickerView.v.setVisibility(0);
        }
        timePickerView.t.j.add(this);
        timePickerView.setOnSelectionChangeListener(this);
        timePickerView.setOnPeriodChangeListener(this);
        timePickerView.setOnActionUpListener(this);
        for (int i = 0; i < 12; i++) {
            Resources resources = this.a.getResources();
            String[] strArr = f;
            strArr[i] = j22.a(resources, strArr[i], j22.NUMBER_FORMAT);
        }
        for (int i2 = 0; i2 < 12; i2++) {
            Resources resources2 = this.a.getResources();
            String[] strArr2 = h;
            strArr2[i2] = j22.a(resources2, strArr2[i2], j22.ZERO_LEADING_NUMBER_FORMAT);
        }
        invalidate();
    }

    @Override // defpackage.zn
    public final void a(float f2, boolean z) {
        if (this.e) {
            return;
        }
        j22 j22Var = this.b;
        int i = j22Var.d;
        int i2 = j22Var.e;
        int iRound = Math.round(f2);
        int i3 = j22Var.f;
        TimePickerView timePickerView = this.a;
        if (i3 == 12) {
            j22Var.d((iRound + 3) / 6);
            this.c = (float) Math.floor(j22Var.e * 6);
        } else {
            int i4 = (iRound + 15) / 30;
            if (j22Var.c == 1) {
                i4 %= 12;
                if (timePickerView.u.u.u == 2) {
                    i4 += 12;
                }
            }
            j22Var.c(i4);
            this.d = (j22Var.b() * 30) % 360;
        }
        if (z) {
            return;
        }
        f();
        if (j22Var.e == i2 && j22Var.d == i) {
            return;
        }
        timePickerView.performHapticFeedback(4);
    }

    @Override // defpackage.n22
    public final void b() {
        this.a.setVisibility(0);
    }

    @Override // defpackage.t22
    public final void c(int i) {
        e(i, true);
    }

    @Override // defpackage.n22
    public final void d() {
        this.a.setVisibility(8);
    }

    public final void e(int i, boolean z) {
        String[] strArr;
        int i2;
        byte b = 0;
        byte b2 = 1;
        boolean z2 = i == 12;
        TimePickerView timePickerView = this.a;
        timePickerView.setAnimateOnTouchUp(z2);
        j22 j22Var = this.b;
        j22Var.f = i;
        int i3 = j22Var.c;
        if (z2) {
            strArr = h;
        } else {
            strArr = i3 == 1 ? g : f;
        }
        if (z2) {
            i2 = qh1.material_minute_suffix;
        } else {
            i2 = i3 == 1 ? qh1.material_hour_24h_suffix : qh1.material_hour_suffix;
        }
        timePickerView.setValues(strArr, i2);
        timePickerView.setCurrentLevel((j22Var.f == 10 && i3 == 1 && j22Var.d >= 12) ? 2 : 1);
        timePickerView.setHandRotation(z2 ? this.c : this.d, z);
        timePickerView.setActiveSelection(i);
        timePickerView.setMinuteHourDelegate(new m22(this, timePickerView.getContext(), qh1.material_hour_selection, b));
        timePickerView.setHourClickDelegate(new m22(this, timePickerView.getContext(), qh1.material_minute_selection, b2));
    }

    public final void f() {
        j22 j22Var = this.b;
        int i = j22Var.g;
        int iB = j22Var.b();
        int i2 = j22Var.e;
        TimePickerView timePickerView = this.a;
        Chip chip = timePickerView.s;
        Chip chip2 = timePickerView.r;
        timePickerView.v.b(i == 1 ? pg1.material_clock_period_pm_button : pg1.material_clock_period_am_button, true);
        Locale locale = timePickerView.getResources().getConfiguration().locale;
        String str = String.format(locale, j22.ZERO_LEADING_NUMBER_FORMAT, Integer.valueOf(i2));
        String str2 = String.format(locale, j22.ZERO_LEADING_NUMBER_FORMAT, Integer.valueOf(iB));
        if (!TextUtils.equals(chip2.getText(), str)) {
            chip2.setText(str);
        }
        if (TextUtils.equals(chip.getText(), str2)) {
            return;
        }
        chip.setText(str2);
    }

    @Override // defpackage.n22
    public final void invalidate() {
        j22 j22Var = this.b;
        this.d = (j22Var.b() * 30) % 360;
        this.c = j22Var.e * 6;
        e(j22Var.f, false);
        f();
    }
}
