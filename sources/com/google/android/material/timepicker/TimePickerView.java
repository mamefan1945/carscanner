package com.google.android.material.timepicker;

import android.content.Context;
import android.util.AttributeSet;
import android.view.GestureDetector;
import android.view.LayoutInflater;
import android.view.View;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.core.view.AccessibilityDelegateCompat;
import androidx.core.view.ViewCompat;
import com.google.android.material.button.MaterialButtonToggleGroup;
import com.google.android.material.chip.Chip;
import defpackage.at0;
import defpackage.hh1;
import defpackage.pg1;
import defpackage.r22;
import defpackage.rw0;
import defpackage.s22;
import defpackage.t22;
import defpackage.yn;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
class TimePickerView extends ConstraintLayout {
    public static final /* synthetic */ int A = 0;
    public final Chip r;
    public final Chip s;
    public final ClockHandView t;
    public final ClockFaceView u;
    public final MaterialButtonToggleGroup v;
    public final i w;
    public s22 x;
    public t22 y;
    public r22 z;

    public TimePickerView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.w = new i(this);
        LayoutInflater.from(context).inflate(hh1.material_timepicker, this);
        this.u = (ClockFaceView) findViewById(pg1.material_clock_face);
        MaterialButtonToggleGroup materialButtonToggleGroup = (MaterialButtonToggleGroup) findViewById(pg1.material_clock_period_toggle);
        this.v = materialButtonToggleGroup;
        materialButtonToggleGroup.c.add(new rw0() { // from class: com.google.android.material.timepicker.h
            @Override // defpackage.rw0
            public final void a(int i2, boolean z) {
                if (!z) {
                    int i3 = TimePickerView.A;
                    return;
                }
                s22 s22Var = this.a.x;
                if (s22Var != null) {
                    ((e) s22Var).b.e(i2 == pg1.material_clock_period_pm_button ? 1 : 0);
                }
            }
        });
        this.r = (Chip) findViewById(pg1.material_minute_tv);
        this.s = (Chip) findViewById(pg1.material_hour_tv);
        this.t = (ClockHandView) findViewById(pg1.material_clock_hand);
        setupDoubleTap();
        setUpDisplay();
    }

    private void setUpDisplay() {
        int i = pg1.selection_type;
        Chip chip = this.r;
        chip.setTag(i, 12);
        Chip chip2 = this.s;
        chip2.setTag(i, 10);
        i iVar = this.w;
        chip.setOnClickListener(iVar);
        chip2.setOnClickListener(iVar);
        chip.setAccessibilityClassName("android.view.View");
        chip2.setAccessibilityClassName("android.view.View");
    }

    private void setupDoubleTap() {
        at0 at0Var = new at0(new GestureDetector(getContext(), new j(this)), (byte) 1);
        this.r.setOnTouchListener(at0Var);
        this.s.setOnTouchListener(at0Var);
    }

    @Override // android.view.View
    public final void onVisibilityChanged(View view, int i) {
        super.onVisibilityChanged(view, i);
        if (view == this && i == 0) {
            this.s.sendAccessibilityEvent(8);
        }
    }

    public void setActiveSelection(int i) {
        boolean z = i == 12;
        Chip chip = this.r;
        chip.setChecked(z);
        ViewCompat.setAccessibilityLiveRegion(chip, z ? 2 : 0);
        boolean z2 = i == 10;
        Chip chip2 = this.s;
        chip2.setChecked(z2);
        ViewCompat.setAccessibilityLiveRegion(chip2, z2 ? 2 : 0);
    }

    public void setAnimateOnTouchUp(boolean z) {
        this.t.setAnimateOnTouchUp(z);
    }

    public void setCurrentLevel(int i) {
        this.u.setCurrentLevel(i);
    }

    public void setHandRotation(float f) {
        this.t.setHandRotation(f);
    }

    public void setHourClickDelegate(AccessibilityDelegateCompat accessibilityDelegateCompat) {
        ViewCompat.setAccessibilityDelegate(this.r, accessibilityDelegateCompat);
    }

    public void setMinuteHourDelegate(AccessibilityDelegateCompat accessibilityDelegateCompat) {
        ViewCompat.setAccessibilityDelegate(this.s, accessibilityDelegateCompat);
    }

    public void setOnActionUpListener(yn ynVar) {
        this.t.setOnActionUpListener(ynVar);
    }

    public void setOnDoubleTapListener(r22 r22Var) {
        this.z = r22Var;
    }

    public void setOnPeriodChangeListener(s22 s22Var) {
        this.x = s22Var;
    }

    public void setOnSelectionChangeListener(t22 t22Var) {
        this.y = t22Var;
    }

    public void setValues(String[] strArr, int i) {
        this.u.setValues(strArr, i);
    }

    public void setHandRotation(float f, boolean z) {
        this.t.setHandRotation(f, z);
    }

    public TimePickerView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, 0);
    }

    public TimePickerView(Context context) {
        this(context, null);
    }
}
