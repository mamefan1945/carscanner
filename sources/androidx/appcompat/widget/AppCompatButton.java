package androidx.appcompat.widget;

import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.text.InputFilter;
import android.util.AttributeSet;
import android.view.ActionMode;
import android.view.accessibility.AccessibilityEvent;
import android.view.accessibility.AccessibilityNodeInfo;
import android.widget.Button;
import androidx.core.widget.TextViewCompat;
import defpackage.c32;
import defpackage.c9;
import defpackage.cd;
import defpackage.ea;
import defpackage.ma;
import defpackage.of1;
import defpackage.wd2;
import defpackage.x22;
import defpackage.x7;
import defpackage.z12;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AppCompatButton extends Button implements cd, c32 {
    private c9 mAppCompatEmojiTextHelper;
    private final x7 mBackgroundTintHelper;
    private final ea mTextHelper;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public AppCompatButton(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        x22.a(context);
        z12.a(this, getContext());
        x7 x7Var = new x7(this);
        this.mBackgroundTintHelper = x7Var;
        x7Var.d(attributeSet, i);
        ea eaVar = new ea(this);
        this.mTextHelper = eaVar;
        eaVar.f(attributeSet, i);
        eaVar.b();
        getEmojiTextViewHelper().a(attributeSet, i);
    }

    private c9 getEmojiTextViewHelper() {
        c9 c9Var = this.mAppCompatEmojiTextHelper;
        if (c9Var != null) {
            return c9Var;
        }
        c9 c9Var2 = new c9(this);
        this.mAppCompatEmojiTextHelper = c9Var2;
        return c9Var2;
    }

    @Override // android.widget.TextView, android.view.View
    public void drawableStateChanged() {
        super.drawableStateChanged();
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.a();
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView, defpackage.cd
    public int getAutoSizeMaxTextSize() {
        if (wd2.c) {
            return super.getAutoSizeMaxTextSize();
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            return Math.round(eaVar.i.e);
        }
        return -1;
    }

    @Override // android.widget.TextView, defpackage.cd
    public int getAutoSizeMinTextSize() {
        if (wd2.c) {
            return super.getAutoSizeMinTextSize();
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            return Math.round(eaVar.i.d);
        }
        return -1;
    }

    @Override // android.widget.TextView, defpackage.cd
    public int getAutoSizeStepGranularity() {
        if (wd2.c) {
            return super.getAutoSizeStepGranularity();
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            return Math.round(eaVar.i.c);
        }
        return -1;
    }

    @Override // android.widget.TextView, defpackage.cd
    public int[] getAutoSizeTextAvailableSizes() {
        if (wd2.c) {
            return super.getAutoSizeTextAvailableSizes();
        }
        ea eaVar = this.mTextHelper;
        return eaVar != null ? eaVar.i.f : new int[0];
    }

    @Override // android.widget.TextView, defpackage.cd
    public int getAutoSizeTextType() {
        if (wd2.c) {
            return super.getAutoSizeTextType() == 1 ? 1 : 0;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            return eaVar.i.a;
        }
        return 0;
    }

    @Override // android.widget.TextView
    public ActionMode.Callback getCustomSelectionActionModeCallback() {
        return TextViewCompat.unwrapCustomSelectionActionModeCallback(super.getCustomSelectionActionModeCallback());
    }

    public ColorStateList getSupportBackgroundTintList() {
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            return x7Var.b();
        }
        return null;
    }

    public PorterDuff.Mode getSupportBackgroundTintMode() {
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            return x7Var.c();
        }
        return null;
    }

    @Override // defpackage.c32
    public ColorStateList getSupportCompoundDrawablesTintList() {
        return this.mTextHelper.d();
    }

    @Override // defpackage.c32
    public PorterDuff.Mode getSupportCompoundDrawablesTintMode() {
        return this.mTextHelper.e();
    }

    public boolean isEmojiCompatEnabled() {
        return getEmojiTextViewHelper().b.isEnabled();
    }

    @Override // android.view.View
    public void onInitializeAccessibilityEvent(AccessibilityEvent accessibilityEvent) {
        super.onInitializeAccessibilityEvent(accessibilityEvent);
        accessibilityEvent.setClassName(Button.class.getName());
    }

    @Override // android.view.View
    public void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
        super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
        accessibilityNodeInfo.setClassName(Button.class.getName());
    }

    @Override // android.widget.TextView, android.view.View
    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
        super.onLayout(z, i, i2, i3, i4);
        ea eaVar = this.mTextHelper;
        if (eaVar == null || wd2.c) {
            return;
        }
        eaVar.i.a();
    }

    @Override // android.widget.TextView
    public void onTextChanged(CharSequence charSequence, int i, int i2, int i3) {
        super.onTextChanged(charSequence, i, i2, i3);
        ea eaVar = this.mTextHelper;
        if (eaVar == null || wd2.c || !eaVar.i.f()) {
            return;
        }
        this.mTextHelper.i.a();
    }

    @Override // android.widget.TextView
    public void setAllCaps(boolean z) {
        super.setAllCaps(z);
        getEmojiTextViewHelper().b(z);
    }

    @Override // android.widget.TextView, defpackage.cd
    public void setAutoSizeTextTypeUniformWithConfiguration(int i, int i2, int i3, int i4) {
        if (wd2.c) {
            super.setAutoSizeTextTypeUniformWithConfiguration(i, i2, i3, i4);
            return;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.i(i, i2, i3, i4);
        }
    }

    @Override // android.widget.TextView, defpackage.cd
    public void setAutoSizeTextTypeUniformWithPresetSizes(int[] iArr, int i) {
        if (wd2.c) {
            super.setAutoSizeTextTypeUniformWithPresetSizes(iArr, i);
            return;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.j(iArr, i);
        }
    }

    @Override // android.widget.TextView, defpackage.cd
    public void setAutoSizeTextTypeWithDefaults(int i) {
        if (wd2.c) {
            super.setAutoSizeTextTypeWithDefaults(i);
            return;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.k(i);
        }
    }

    @Override // android.view.View
    public void setBackgroundDrawable(Drawable drawable) {
        super.setBackgroundDrawable(drawable);
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.e();
        }
    }

    @Override // android.view.View
    public void setBackgroundResource(int i) {
        super.setBackgroundResource(i);
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.f(i);
        }
    }

    @Override // android.widget.TextView
    public void setCustomSelectionActionModeCallback(ActionMode.Callback callback) {
        super.setCustomSelectionActionModeCallback(TextViewCompat.wrapCustomSelectionActionModeCallback(this, callback));
    }

    public void setEmojiCompatEnabled(boolean z) {
        getEmojiTextViewHelper().c(z);
    }

    @Override // android.widget.TextView
    public void setFilters(InputFilter[] inputFilterArr) {
        super.setFilters(getEmojiTextViewHelper().b.getFilters(inputFilterArr));
    }

    public void setSupportAllCaps(boolean z) {
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.a.setAllCaps(z);
        }
    }

    public void setSupportBackgroundTintList(ColorStateList colorStateList) {
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.h(colorStateList);
        }
    }

    public void setSupportBackgroundTintMode(PorterDuff.Mode mode) {
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.i(mode);
        }
    }

    @Override // defpackage.c32
    public void setSupportCompoundDrawablesTintList(ColorStateList colorStateList) {
        this.mTextHelper.l(colorStateList);
        this.mTextHelper.b();
    }

    @Override // defpackage.c32
    public void setSupportCompoundDrawablesTintMode(PorterDuff.Mode mode) {
        this.mTextHelper.m(mode);
        this.mTextHelper.b();
    }

    @Override // android.widget.TextView
    public void setTextAppearance(Context context, int i) {
        super.setTextAppearance(context, i);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.g(context, i);
        }
    }

    @Override // android.widget.TextView
    public void setTextSize(int i, float f) {
        boolean z = wd2.c;
        if (z) {
            super.setTextSize(i, f);
            return;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            ma maVar = eaVar.i;
            if (z || maVar.f()) {
                return;
            }
            maVar.g(i, f);
        }
    }

    public AppCompatButton(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, of1.buttonStyle);
    }

    public AppCompatButton(Context context) {
        this(context, null);
    }
}
