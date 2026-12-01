package com.google.android.material.timepicker;

import android.content.res.Resources;
import android.text.InputFilter;
import android.view.View;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.TextView;
import com.google.android.material.button.MaterialButtonToggleGroup;
import com.google.android.material.textfield.TextInputLayout;
import defpackage.i1;
import defpackage.j22;
import defpackage.n22;
import defpackage.p22;
import defpackage.pg1;
import defpackage.q22;
import defpackage.qh1;
import defpackage.rw0;
import defpackage.t22;
import defpackage.vd2;
import defpackage.zx0;
import java.util.Arrays;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g implements t22, n22 {
    public final LinearLayout a;
    public final j22 b;
    public final p22 c;
    public final p22 d;
    public final ChipTextInputComboView e;
    public final ChipTextInputComboView f;
    public final EditText g;
    public final EditText h;
    public final MaterialButtonToggleGroup i;

    public g(LinearLayout linearLayout, j22 j22Var) {
        p22 p22Var = new p22(this, (byte) 0);
        this.c = p22Var;
        p22 p22Var2 = new p22(this, (byte) 1);
        this.d = p22Var2;
        this.a = linearLayout;
        this.b = j22Var;
        Resources resources = linearLayout.getResources();
        ChipTextInputComboView chipTextInputComboView = (ChipTextInputComboView) linearLayout.findViewById(pg1.material_minute_text_input);
        this.e = chipTextInputComboView;
        ChipTextInputComboView chipTextInputComboView2 = (ChipTextInputComboView) linearLayout.findViewById(pg1.material_hour_text_input);
        this.f = chipTextInputComboView2;
        int i = pg1.material_label;
        View viewFindViewById = chipTextInputComboView.findViewById(i);
        TextInputLayout textInputLayout = chipTextInputComboView.b;
        View viewFindViewById2 = chipTextInputComboView2.findViewById(i);
        TextInputLayout textInputLayout2 = chipTextInputComboView2.b;
        ((TextView) viewFindViewById).setText(resources.getString(qh1.material_timepicker_minute));
        ((TextView) viewFindViewById2).setText(resources.getString(qh1.material_timepicker_hour));
        int i2 = pg1.selection_type;
        chipTextInputComboView.setTag(i2, 12);
        chipTextInputComboView2.setTag(i2, 10);
        if (j22Var.c == 0) {
            MaterialButtonToggleGroup materialButtonToggleGroup = (MaterialButtonToggleGroup) linearLayout.findViewById(pg1.material_clock_period_toggle);
            this.i = materialButtonToggleGroup;
            materialButtonToggleGroup.c.add(new rw0() { // from class: o22
                @Override // defpackage.rw0
                public final void a(int i3, boolean z) {
                    if (z) {
                        this.a.b.e(i3 == pg1.material_clock_period_pm_button ? 1 : 0);
                    }
                }
            });
            this.i.setVisibility(0);
            f();
        }
        i1 i1Var = new i1(this, (byte) 7);
        chipTextInputComboView2.setOnClickListener(i1Var);
        chipTextInputComboView.setOnClickListener(i1Var);
        zx0 zx0Var = j22Var.b;
        EditText editText = chipTextInputComboView2.c;
        InputFilter[] filters = editText.getFilters();
        InputFilter[] inputFilterArr = (InputFilter[]) Arrays.copyOf(filters, filters.length + 1);
        inputFilterArr[filters.length] = zx0Var;
        editText.setFilters(inputFilterArr);
        zx0 zx0Var2 = j22Var.a;
        EditText editText2 = chipTextInputComboView.c;
        InputFilter[] filters2 = editText2.getFilters();
        InputFilter[] inputFilterArr2 = (InputFilter[]) Arrays.copyOf(filters2, filters2.length + 1);
        inputFilterArr2[filters2.length] = zx0Var2;
        editText2.setFilters(inputFilterArr2);
        EditText editText3 = textInputLayout2.getEditText();
        this.g = editText3;
        EditText editText4 = textInputLayout.getEditText();
        this.h = editText4;
        f fVar = new f(chipTextInputComboView2, chipTextInputComboView, j22Var);
        chipTextInputComboView2.setChipDelegate(new q22(linearLayout.getContext(), qh1.material_hour_selection, j22Var, (byte) 0));
        chipTextInputComboView.setChipDelegate(new q22(linearLayout.getContext(), qh1.material_minute_selection, j22Var, (byte) 1));
        editText3.addTextChangedListener(p22Var2);
        editText4.addTextChangedListener(p22Var);
        e(j22Var);
        EditText editText5 = textInputLayout2.getEditText();
        EditText editText6 = textInputLayout.getEditText();
        editText5.setImeOptions(268435461);
        editText6.setImeOptions(268435462);
        editText5.setOnEditorActionListener(fVar);
        editText5.setOnKeyListener(fVar);
        editText6.setOnKeyListener(fVar);
    }

    public final void a() {
        j22 j22Var = this.b;
        this.e.setChecked(j22Var.f == 12);
        this.f.setChecked(j22Var.f == 10);
    }

    @Override // defpackage.n22
    public final void b() {
        this.a.setVisibility(0);
        c(this.b.f);
    }

    @Override // defpackage.t22
    public final void c(int i) {
        this.b.f = i;
        this.e.setChecked(i == 12);
        this.f.setChecked(i == 10);
        f();
    }

    @Override // defpackage.n22
    public final void d() {
        LinearLayout linearLayout = this.a;
        View focusedChild = linearLayout.getFocusedChild();
        if (focusedChild != null) {
            vd2.e(focusedChild, false);
        }
        linearLayout.setVisibility(8);
    }

    public final void e(j22 j22Var) {
        EditText editText = this.g;
        p22 p22Var = this.d;
        editText.removeTextChangedListener(p22Var);
        EditText editText2 = this.h;
        p22 p22Var2 = this.c;
        editText2.removeTextChangedListener(p22Var2);
        Locale locale = this.a.getResources().getConfiguration().locale;
        String str = String.format(locale, j22.ZERO_LEADING_NUMBER_FORMAT, Integer.valueOf(j22Var.e));
        String str2 = String.format(locale, j22.ZERO_LEADING_NUMBER_FORMAT, Integer.valueOf(j22Var.b()));
        this.e.setText(str);
        this.f.setText(str2);
        editText.addTextChangedListener(p22Var);
        editText2.addTextChangedListener(p22Var2);
        f();
    }

    public final void f() {
        MaterialButtonToggleGroup materialButtonToggleGroup = this.i;
        if (materialButtonToggleGroup == null) {
            return;
        }
        materialButtonToggleGroup.b(this.b.g == 0 ? pg1.material_clock_period_am_button : pg1.material_clock_period_pm_button, true);
    }

    @Override // defpackage.n22
    public final void invalidate() {
        e(this.b);
    }
}
