package com.google.android.material.timepicker;

import android.text.Editable;
import android.text.TextUtils;
import com.google.android.material.chip.Chip;
import defpackage.j22;
import defpackage.x12;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends x12 {
    public final /* synthetic */ ChipTextInputComboView a;

    public a(ChipTextInputComboView chipTextInputComboView) {
        this.a = chipTextInputComboView;
    }

    @Override // android.text.TextWatcher
    public final void afterTextChanged(Editable editable) {
        boolean zIsEmpty = TextUtils.isEmpty(editable);
        ChipTextInputComboView chipTextInputComboView = this.a;
        Chip chip = chipTextInputComboView.a;
        if (zIsEmpty) {
            chip.setText(j22.a(chipTextInputComboView.getResources(), "00", j22.ZERO_LEADING_NUMBER_FORMAT));
            return;
        }
        int i = ChipTextInputComboView.f;
        String strA = j22.a(chipTextInputComboView.getResources(), editable, j22.ZERO_LEADING_NUMBER_FORMAT);
        if (TextUtils.isEmpty(strA)) {
            strA = j22.a(chipTextInputComboView.getResources(), "00", j22.ZERO_LEADING_NUMBER_FORMAT);
        }
        chip.setText(strA);
    }
}
