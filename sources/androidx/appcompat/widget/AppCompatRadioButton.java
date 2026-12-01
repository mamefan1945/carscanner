package androidx.appcompat.widget;

import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.text.InputFilter;
import android.util.AttributeSet;
import android.widget.RadioButton;
import androidx.appcompat.content.res.AppCompatResources;
import defpackage.a8;
import defpackage.b32;
import defpackage.c32;
import defpackage.c9;
import defpackage.ea;
import defpackage.of1;
import defpackage.x22;
import defpackage.x7;
import defpackage.z12;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AppCompatRadioButton extends RadioButton implements b32, c32 {
    private c9 mAppCompatEmojiTextHelper;
    private final x7 mBackgroundTintHelper;
    private final a8 mCompoundButtonHelper;
    private final ea mTextHelper;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public AppCompatRadioButton(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        x22.a(context);
        z12.a(this, getContext());
        a8 a8Var = new a8(this);
        this.mCompoundButtonHelper = a8Var;
        a8Var.b(attributeSet, i);
        x7 x7Var = new x7(this);
        this.mBackgroundTintHelper = x7Var;
        x7Var.d(attributeSet, i);
        ea eaVar = new ea(this);
        this.mTextHelper = eaVar;
        eaVar.f(attributeSet, i);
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

    @Override // android.widget.CompoundButton, android.widget.TextView, android.view.View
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

    @Override // defpackage.b32
    public ColorStateList getSupportButtonTintList() {
        a8 a8Var = this.mCompoundButtonHelper;
        if (a8Var != null) {
            return a8Var.b;
        }
        return null;
    }

    public PorterDuff.Mode getSupportButtonTintMode() {
        a8 a8Var = this.mCompoundButtonHelper;
        if (a8Var != null) {
            return a8Var.c;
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

    @Override // android.widget.TextView
    public void setAllCaps(boolean z) {
        super.setAllCaps(z);
        getEmojiTextViewHelper().b(z);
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

    @Override // android.widget.CompoundButton
    public void setButtonDrawable(Drawable drawable) {
        super.setButtonDrawable(drawable);
        a8 a8Var = this.mCompoundButtonHelper;
        if (a8Var != null) {
            if (a8Var.f) {
                a8Var.f = false;
            } else {
                a8Var.f = true;
                a8Var.a();
            }
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawables(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawables(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesRelative(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawablesRelative(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    public void setEmojiCompatEnabled(boolean z) {
        getEmojiTextViewHelper().c(z);
    }

    @Override // android.widget.TextView
    public void setFilters(InputFilter[] inputFilterArr) {
        super.setFilters(getEmojiTextViewHelper().b.getFilters(inputFilterArr));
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

    @Override // defpackage.b32
    public void setSupportButtonTintList(ColorStateList colorStateList) {
        a8 a8Var = this.mCompoundButtonHelper;
        if (a8Var != null) {
            a8Var.b = colorStateList;
            a8Var.d = true;
            a8Var.a();
        }
    }

    @Override // defpackage.b32
    public void setSupportButtonTintMode(PorterDuff.Mode mode) {
        a8 a8Var = this.mCompoundButtonHelper;
        if (a8Var != null) {
            a8Var.c = mode;
            a8Var.e = true;
            a8Var.a();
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

    @Override // android.widget.CompoundButton
    public void setButtonDrawable(int i) {
        setButtonDrawable(AppCompatResources.getDrawable(getContext(), i));
    }

    public AppCompatRadioButton(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, of1.radioButtonStyle);
    }

    public AppCompatRadioButton(Context context) {
        this(context, null);
    }
}
