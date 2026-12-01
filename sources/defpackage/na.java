package defpackage;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.text.InputFilter;
import android.util.AttributeSet;
import android.widget.ToggleButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class na extends ToggleButton implements c32 {
    public final x7 a;
    public final ea b;
    public c9 c;

    public na(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        z12.a(this, getContext());
        x7 x7Var = new x7(this);
        this.a = x7Var;
        x7Var.d(attributeSet, i);
        ea eaVar = new ea(this);
        this.b = eaVar;
        eaVar.f(attributeSet, i);
        getEmojiTextViewHelper().a(attributeSet, i);
    }

    private c9 getEmojiTextViewHelper() {
        c9 c9Var = this.c;
        if (c9Var != null) {
            return c9Var;
        }
        c9 c9Var2 = new c9(this);
        this.c = c9Var2;
        return c9Var2;
    }

    @Override // android.widget.ToggleButton, android.widget.CompoundButton, android.widget.TextView, android.view.View
    public final void drawableStateChanged() {
        super.drawableStateChanged();
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.a();
        }
        ea eaVar = this.b;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    public ColorStateList getSupportBackgroundTintList() {
        x7 x7Var = this.a;
        if (x7Var != null) {
            return x7Var.b();
        }
        return null;
    }

    public PorterDuff.Mode getSupportBackgroundTintMode() {
        x7 x7Var = this.a;
        if (x7Var != null) {
            return x7Var.c();
        }
        return null;
    }

    @Override // defpackage.c32
    public ColorStateList getSupportCompoundDrawablesTintList() {
        return this.b.d();
    }

    @Override // defpackage.c32
    public PorterDuff.Mode getSupportCompoundDrawablesTintMode() {
        return this.b.e();
    }

    @Override // android.widget.TextView
    public void setAllCaps(boolean z) {
        super.setAllCaps(z);
        getEmojiTextViewHelper().b(z);
    }

    @Override // android.widget.ToggleButton, android.view.View
    public void setBackgroundDrawable(Drawable drawable) {
        super.setBackgroundDrawable(drawable);
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.e();
        }
    }

    @Override // android.view.View
    public void setBackgroundResource(int i) {
        super.setBackgroundResource(i);
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.f(i);
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawables(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawables(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.b;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesRelative(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawablesRelative(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.b;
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
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.h(colorStateList);
        }
    }

    public void setSupportBackgroundTintMode(PorterDuff.Mode mode) {
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.i(mode);
        }
    }

    @Override // defpackage.c32
    public void setSupportCompoundDrawablesTintList(ColorStateList colorStateList) {
        ea eaVar = this.b;
        eaVar.l(colorStateList);
        eaVar.b();
    }

    @Override // defpackage.c32
    public void setSupportCompoundDrawablesTintMode(PorterDuff.Mode mode) {
        ea eaVar = this.b;
        eaVar.m(mode);
        eaVar.b();
    }

    public na(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, R.attr.buttonStyleToggle);
    }
}
