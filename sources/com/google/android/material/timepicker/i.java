package com.google.android.material.timepicker;

import android.view.View;
import defpackage.pg1;
import defpackage.t22;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i implements View.OnClickListener {
    public final /* synthetic */ TimePickerView a;

    public i(TimePickerView timePickerView) {
        this.a = timePickerView;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        t22 t22Var = this.a.y;
        if (t22Var != null) {
            t22Var.c(((Integer) view.getTag(pg1.selection_type)).intValue());
        }
    }
}
