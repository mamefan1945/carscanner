package com.google.android.material.checkbox;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.PorterDuff;
import android.graphics.Rect;
import android.graphics.drawable.AnimatedStateListDrawable;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.os.Parcelable;
import android.text.TextUtils;
import android.util.AttributeSet;
import android.view.View;
import android.view.accessibility.AccessibilityNodeInfo;
import android.view.autofill.AutofillManager;
import android.widget.CompoundButton;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.appcompat.widget.AppCompatCheckBox;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.widget.CompoundButtonCompat;
import androidx.vectordrawable.graphics.drawable.AnimatedVectorDrawableCompat;
import defpackage.a32;
import defpackage.bw0;
import defpackage.di1;
import defpackage.ex0;
import defpackage.fg1;
import defpackage.fx0;
import defpackage.ix0;
import defpackage.nf1;
import defpackage.nx0;
import defpackage.pg1;
import defpackage.qf;
import defpackage.qh1;
import defpackage.rx0;
import defpackage.u00;
import defpackage.uh1;
import defpackage.vd2;
import defpackage.wg0;
import defpackage.y12;
import java.util.Iterator;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MaterialCheckBox extends AppCompatCheckBox {
    public static final int STATE_CHECKED = 1;
    public static final int STATE_INDETERMINATE = 2;
    public static final int STATE_UNCHECKED = 0;
    public static final int u = uh1.Widget_MaterialComponents_CompoundButton_CheckBox;
    public static final int[] v = {nf1.state_indeterminate};
    public static final int[] w;
    public static final int[][] x;
    public static final int y;
    public final LinkedHashSet a;
    public final LinkedHashSet b;
    public ColorStateList c;
    public boolean d;
    public boolean e;
    public boolean f;
    public CharSequence g;
    public Drawable h;
    public Drawable i;
    public boolean j;
    public ColorStateList k;
    public ColorStateList l;
    public PorterDuff.Mode m;
    public int n;
    public int[] o;
    public boolean p;
    public CharSequence q;
    public CompoundButton.OnCheckedChangeListener r;
    public final AnimatedVectorDrawableCompat s;
    public final ex0 t;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnCheckedStateChangedListener {
        void onCheckedStateChangedListener(MaterialCheckBox materialCheckBox, int i);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnErrorChangedListener {
        void onErrorChanged(MaterialCheckBox materialCheckBox, boolean z);
    }

    static {
        int i = nf1.state_error;
        w = new int[]{i};
        x = new int[][]{new int[]{R.attr.state_enabled, i}, new int[]{R.attr.state_enabled, R.attr.state_checked}, new int[]{R.attr.state_enabled, -16842912}, new int[]{-16842910, R.attr.state_checked}, new int[]{-16842910, -16842912}};
        y = Resources.getSystem().getIdentifier("btn_check_material_anim", "drawable", "android");
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public MaterialCheckBox(Context context, AttributeSet attributeSet, int i) {
        int i2 = u;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        this.a = new LinkedHashSet();
        this.b = new LinkedHashSet();
        this.s = AnimatedVectorDrawableCompat.create(getContext(), fg1.mtrl_checkbox_button_checked_unchecked);
        this.t = new ex0(this);
        Context context2 = getContext();
        this.h = CompoundButtonCompat.getButtonDrawable(this);
        this.k = getSuperButtonTintList();
        setSupportButtonTintList(null);
        a32 a32VarE = y12.e(context2, attributeSet, di1.MaterialCheckBox, i, i2, new int[0]);
        TypedArray typedArray = a32VarE.b;
        this.i = a32VarE.b(di1.MaterialCheckBox_buttonIcon);
        if (this.h != null && bw0.b(context2, nf1.isMaterial3Theme, false)) {
            int resourceId = typedArray.getResourceId(di1.MaterialCheckBox_android_button, 0);
            int resourceId2 = typedArray.getResourceId(di1.MaterialCheckBox_buttonCompat, 0);
            if (resourceId == y && resourceId2 == 0) {
                super.setButtonDrawable((Drawable) null);
                this.h = AppCompatResources.getDrawable(context2, fg1.mtrl_checkbox_button);
                this.j = true;
                if (this.i == null) {
                    this.i = AppCompatResources.getDrawable(context2, fg1.mtrl_checkbox_button_icon);
                }
            }
        }
        this.l = nx0.a(context2, a32VarE, di1.MaterialCheckBox_buttonIconTint);
        this.m = vd2.g(typedArray.getInt(di1.MaterialCheckBox_buttonIconTintMode, -1), PorterDuff.Mode.SRC_IN);
        this.d = typedArray.getBoolean(di1.MaterialCheckBox_useMaterialThemeColors, false);
        this.e = typedArray.getBoolean(di1.MaterialCheckBox_centerIfNoTextEnabled, true);
        this.f = typedArray.getBoolean(di1.MaterialCheckBox_errorShown, false);
        this.g = typedArray.getText(di1.MaterialCheckBox_errorAccessibilityLabel);
        int i3 = di1.MaterialCheckBox_checkedState;
        if (typedArray.hasValue(i3)) {
            setCheckedState(typedArray.getInt(i3, 0));
        }
        a32VarE.g();
        a();
    }

    private String getButtonStateDescription() {
        int i = this.n;
        if (i == 1) {
            return getResources().getString(qh1.mtrl_checkbox_state_description_checked);
        }
        return i == 0 ? getResources().getString(qh1.mtrl_checkbox_state_description_unchecked) : getResources().getString(qh1.mtrl_checkbox_state_description_indeterminate);
    }

    private ColorStateList getMaterialThemeColorsTintList() {
        ColorStateList colorStateList = this.c;
        if (colorStateList != null) {
            return colorStateList;
        }
        int iB = ix0.b(nf1.colorControlActivated, this);
        int iB2 = ix0.b(nf1.colorError, this);
        int iB3 = ix0.b(nf1.colorSurface, this);
        int iB4 = ix0.b(nf1.colorOnSurface, this);
        ColorStateList colorStateList2 = new ColorStateList(x, new int[]{ix0.f(1.0f, iB3, iB2), ix0.f(1.0f, iB3, iB), ix0.f(0.54f, iB3, iB4), ix0.f(0.38f, iB3, iB4), ix0.f(0.38f, iB3, iB4)});
        this.c = colorStateList2;
        return colorStateList2;
    }

    private ColorStateList getSuperButtonTintList() {
        ColorStateList colorStateList = this.k;
        if (colorStateList != null) {
            return colorStateList;
        }
        return super.getButtonTintList() != null ? super.getButtonTintList() : getSupportButtonTintList();
    }

    private void setDefaultStateDescription() {
        if (Build.VERSION.SDK_INT < 30 || this.q != null) {
            return;
        }
        super.setStateDescription(getButtonStateDescription());
    }

    private void setUpDefaultButtonDrawableAnimationIfNeeded() {
        if (this.j) {
            AnimatedVectorDrawableCompat animatedVectorDrawableCompat = this.s;
            if (animatedVectorDrawableCompat != null) {
                ex0 ex0Var = this.t;
                animatedVectorDrawableCompat.unregisterAnimationCallback(ex0Var);
                animatedVectorDrawableCompat.registerAnimationCallback(ex0Var);
            }
            if (Build.VERSION.SDK_INT >= 24) {
                Drawable drawable = this.h;
                if (!(drawable instanceof AnimatedStateListDrawable) || animatedVectorDrawableCompat == null) {
                    return;
                }
                int i = pg1.checked;
                int i2 = pg1.unchecked;
                ((AnimatedStateListDrawable) drawable).addTransition(i, i2, animatedVectorDrawableCompat, false);
                ((AnimatedStateListDrawable) this.h).addTransition(pg1.indeterminate, i2, animatedVectorDrawableCompat, false);
            }
        }
    }

    public final void a() {
        ColorStateList colorStateList;
        ColorStateList colorStateList2;
        this.h = u00.b(this.h, this.k, CompoundButtonCompat.getButtonTintMode(this));
        this.i = u00.b(this.i, this.l, this.m);
        setUpDefaultButtonDrawableAnimationIfNeeded();
        Drawable drawable = this.h;
        if (drawable != null && (colorStateList2 = this.k) != null) {
            DrawableCompat.setTintList(drawable, colorStateList2);
        }
        Drawable drawable2 = this.i;
        if (drawable2 != null && (colorStateList = this.l) != null) {
            DrawableCompat.setTintList(drawable2, colorStateList);
        }
        super.setButtonDrawable(u00.a(this.h, this.i, -1, -1));
        refreshDrawableState();
    }

    public void addOnCheckedStateChangedListener(OnCheckedStateChangedListener onCheckedStateChangedListener) {
        this.b.add(onCheckedStateChangedListener);
    }

    public void addOnErrorChangedListener(OnErrorChangedListener onErrorChangedListener) {
        this.a.add(onErrorChangedListener);
    }

    public void clearOnCheckedStateChangedListeners() {
        this.b.clear();
    }

    public void clearOnErrorChangedListeners() {
        this.a.clear();
    }

    @Override // android.widget.CompoundButton
    public Drawable getButtonDrawable() {
        return this.h;
    }

    public Drawable getButtonIconDrawable() {
        return this.i;
    }

    public ColorStateList getButtonIconTintList() {
        return this.l;
    }

    public PorterDuff.Mode getButtonIconTintMode() {
        return this.m;
    }

    @Override // android.widget.CompoundButton
    public ColorStateList getButtonTintList() {
        return this.k;
    }

    public int getCheckedState() {
        return this.n;
    }

    public CharSequence getErrorAccessibilityLabel() {
        return this.g;
    }

    public boolean isCenterIfNoTextEnabled() {
        return this.e;
    }

    @Override // android.widget.CompoundButton, android.widget.Checkable
    public final boolean isChecked() {
        return this.n == 1;
    }

    public boolean isErrorShown() {
        return this.f;
    }

    public boolean isUseMaterialThemeColors() {
        return this.d;
    }

    @Override // android.widget.TextView, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        if (this.d && this.k == null && this.l == null) {
            setUseMaterialThemeColors(true);
        }
    }

    @Override // android.widget.CompoundButton, android.widget.TextView, android.view.View
    public final int[] onCreateDrawableState(int i) {
        int[] iArrOnCreateDrawableState = super.onCreateDrawableState(i + 2);
        if (getCheckedState() == 2) {
            View.mergeDrawableStates(iArrOnCreateDrawableState, v);
        }
        if (isErrorShown()) {
            View.mergeDrawableStates(iArrOnCreateDrawableState, w);
        }
        this.o = u00.c(iArrOnCreateDrawableState);
        return iArrOnCreateDrawableState;
    }

    @Override // android.widget.CompoundButton, android.widget.TextView, android.view.View
    public final void onDraw(Canvas canvas) {
        Drawable buttonDrawable;
        if (!this.e || !TextUtils.isEmpty(getText()) || (buttonDrawable = CompoundButtonCompat.getButtonDrawable(this)) == null) {
            super.onDraw(canvas);
            return;
        }
        int width = ((getWidth() - buttonDrawable.getIntrinsicWidth()) / 2) * (vd2.f(this) ? -1 : 1);
        int iSave = canvas.save();
        canvas.translate(width, qf.HUE_RED);
        super.onDraw(canvas);
        canvas.restoreToCount(iSave);
        if (getBackground() != null) {
            Rect bounds = buttonDrawable.getBounds();
            DrawableCompat.setHotspotBounds(getBackground(), bounds.left + width, bounds.top, bounds.right + width, bounds.bottom);
        }
    }

    @Override // android.view.View
    public final void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
        super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
        if (accessibilityNodeInfo != null && isErrorShown()) {
            accessibilityNodeInfo.setText(((Object) accessibilityNodeInfo.getText()) + ", " + ((Object) this.g));
        }
    }

    @Override // android.widget.CompoundButton, android.widget.TextView, android.view.View
    public final void onRestoreInstanceState(Parcelable parcelable) {
        if (!(parcelable instanceof fx0)) {
            super.onRestoreInstanceState(parcelable);
            return;
        }
        fx0 fx0Var = (fx0) parcelable;
        super.onRestoreInstanceState(fx0Var.getSuperState());
        setCheckedState(fx0Var.a);
    }

    @Override // android.widget.CompoundButton, android.widget.TextView, android.view.View
    public final Parcelable onSaveInstanceState() {
        fx0 fx0Var = new fx0(super.onSaveInstanceState());
        fx0Var.a = getCheckedState();
        return fx0Var;
    }

    public void removeOnCheckedStateChangedListener(OnCheckedStateChangedListener onCheckedStateChangedListener) {
        this.b.remove(onCheckedStateChangedListener);
    }

    public void removeOnErrorChangedListener(OnErrorChangedListener onErrorChangedListener) {
        this.a.remove(onErrorChangedListener);
    }

    @Override // androidx.appcompat.widget.AppCompatCheckBox, android.widget.CompoundButton
    public void setButtonDrawable(int i) {
        setButtonDrawable(AppCompatResources.getDrawable(getContext(), i));
    }

    public void setButtonIconDrawable(Drawable drawable) {
        this.i = drawable;
        a();
    }

    public void setButtonIconDrawableResource(int i) {
        setButtonIconDrawable(AppCompatResources.getDrawable(getContext(), i));
    }

    public void setButtonIconTintList(ColorStateList colorStateList) {
        if (this.l == colorStateList) {
            return;
        }
        this.l = colorStateList;
        a();
    }

    public void setButtonIconTintMode(PorterDuff.Mode mode) {
        if (this.m == mode) {
            return;
        }
        this.m = mode;
        a();
    }

    @Override // android.widget.CompoundButton
    public void setButtonTintList(ColorStateList colorStateList) {
        if (this.k == colorStateList) {
            return;
        }
        this.k = colorStateList;
        a();
    }

    @Override // android.widget.CompoundButton
    public void setButtonTintMode(PorterDuff.Mode mode) {
        setSupportButtonTintMode(mode);
        a();
    }

    public void setCenterIfNoTextEnabled(boolean z) {
        this.e = z;
    }

    @Override // android.widget.CompoundButton, android.widget.Checkable
    public void setChecked(boolean z) {
        setCheckedState(z ? 1 : 0);
    }

    public void setCheckedState(int i) {
        AutofillManager autofillManagerI;
        CompoundButton.OnCheckedChangeListener onCheckedChangeListener;
        if (this.n != i) {
            this.n = i;
            super.setChecked(i == 1);
            refreshDrawableState();
            setDefaultStateDescription();
            if (this.p) {
                return;
            }
            this.p = true;
            LinkedHashSet linkedHashSet = this.b;
            if (linkedHashSet != null) {
                Iterator it = linkedHashSet.iterator();
                while (it.hasNext()) {
                    ((OnCheckedStateChangedListener) it.next()).onCheckedStateChangedListener(this, this.n);
                }
            }
            if (this.n != 2 && (onCheckedChangeListener = this.r) != null) {
                onCheckedChangeListener.onCheckedChanged(this, isChecked());
            }
            if (Build.VERSION.SDK_INT >= 26 && (autofillManagerI = wg0.i(getContext().getSystemService(wg0.k()))) != null) {
                autofillManagerI.notifyValueChanged(this);
            }
            this.p = false;
        }
    }

    @Override // android.widget.TextView, android.view.View
    public void setEnabled(boolean z) {
        super.setEnabled(z);
    }

    public void setErrorAccessibilityLabel(CharSequence charSequence) {
        this.g = charSequence;
    }

    public void setErrorAccessibilityLabelResource(int i) {
        setErrorAccessibilityLabel(i != 0 ? getResources().getText(i) : null);
    }

    public void setErrorShown(boolean z) {
        if (this.f == z) {
            return;
        }
        this.f = z;
        refreshDrawableState();
        Iterator it = this.a.iterator();
        while (it.hasNext()) {
            ((OnErrorChangedListener) it.next()).onErrorChanged(this, this.f);
        }
    }

    @Override // android.widget.CompoundButton
    public void setOnCheckedChangeListener(CompoundButton.OnCheckedChangeListener onCheckedChangeListener) {
        this.r = onCheckedChangeListener;
    }

    @Override // android.widget.CompoundButton, android.view.View
    public void setStateDescription(CharSequence charSequence) {
        this.q = charSequence;
        if (charSequence == null) {
            setDefaultStateDescription();
        } else {
            super.setStateDescription(charSequence);
        }
    }

    public void setUseMaterialThemeColors(boolean z) {
        this.d = z;
        if (z) {
            CompoundButtonCompat.setButtonTintList(this, getMaterialThemeColorsTintList());
        } else {
            CompoundButtonCompat.setButtonTintList(this, null);
        }
    }

    @Override // android.widget.CompoundButton, android.widget.Checkable
    public final void toggle() {
        setChecked(!isChecked());
    }

    @Override // androidx.appcompat.widget.AppCompatCheckBox, android.widget.CompoundButton
    public void setButtonDrawable(Drawable drawable) {
        this.h = drawable;
        this.j = false;
        a();
    }

    public MaterialCheckBox(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.checkboxStyle);
    }

    public MaterialCheckBox(Context context) {
        this(context, null);
    }
}
