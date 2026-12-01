package com.google.android.material.radiobutton;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import androidx.appcompat.widget.AppCompatRadioButton;
import androidx.core.widget.CompoundButtonCompat;
import defpackage.di1;
import defpackage.ix0;
import defpackage.nf1;
import defpackage.nx0;
import defpackage.rx0;
import defpackage.uh1;
import defpackage.y12;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MaterialRadioButton extends AppCompatRadioButton {
    public static final int c = uh1.Widget_MaterialComponents_CompoundButton_RadioButton;
    public static final int[][] d = {new int[]{R.attr.state_enabled, R.attr.state_checked}, new int[]{R.attr.state_enabled, -16842912}, new int[]{-16842910, R.attr.state_checked}, new int[]{-16842910, -16842912}};
    public ColorStateList a;
    public boolean b;

    /* JADX WARN: Illegal instructions before constructor call */
    public MaterialRadioButton(Context context, AttributeSet attributeSet, int i) {
        int i2 = c;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        Context context2 = getContext();
        TypedArray typedArrayD = y12.d(context2, attributeSet, di1.MaterialRadioButton, i, i2, new int[0]);
        int i3 = di1.MaterialRadioButton_buttonTint;
        if (typedArrayD.hasValue(i3)) {
            CompoundButtonCompat.setButtonTintList(this, nx0.b(context2, typedArrayD, i3));
        }
        this.b = typedArrayD.getBoolean(di1.MaterialRadioButton_useMaterialThemeColors, false);
        typedArrayD.recycle();
    }

    private ColorStateList getMaterialThemeColorsTintList() {
        ColorStateList colorStateList = this.a;
        if (colorStateList != null) {
            return colorStateList;
        }
        int iB = ix0.b(nf1.colorControlActivated, this);
        int iB2 = ix0.b(nf1.colorOnSurface, this);
        int iB3 = ix0.b(nf1.colorSurface, this);
        ColorStateList colorStateList2 = new ColorStateList(d, new int[]{ix0.f(1.0f, iB3, iB), ix0.f(0.54f, iB3, iB2), ix0.f(0.38f, iB3, iB2), ix0.f(0.38f, iB3, iB2)});
        this.a = colorStateList2;
        return colorStateList2;
    }

    public boolean isUseMaterialThemeColors() {
        return this.b;
    }

    @Override // android.widget.TextView, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        if (this.b && CompoundButtonCompat.getButtonTintList(this) == null) {
            setUseMaterialThemeColors(true);
        }
    }

    public void setUseMaterialThemeColors(boolean z) {
        this.b = z;
        if (z) {
            CompoundButtonCompat.setButtonTintList(this, getMaterialThemeColorsTintList());
        } else {
            CompoundButtonCompat.setButtonTintList(this, null);
        }
    }

    public MaterialRadioButton(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.radioButtonStyle);
    }

    public MaterialRadioButton(Context context) {
        this(context, null);
    }
}
