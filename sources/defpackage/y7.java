package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.view.ActionMode;
import android.view.inputmethod.EditorInfo;
import android.view.inputmethod.InputConnection;
import android.widget.CheckedTextView;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.core.view.ViewCompat;
import androidx.core.widget.TextViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class y7 extends CheckedTextView implements c32 {
    public final z7 a;
    public final x7 b;
    public final ea c;
    public c9 d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public y7(Context context, AttributeSet attributeSet, int i) {
        int i2;
        int resourceId;
        int resourceId2;
        super(context, attributeSet, i);
        x22.a(context);
        z12.a(this, getContext());
        ea eaVar = new ea(this);
        this.c = eaVar;
        eaVar.f(attributeSet, i);
        eaVar.b();
        x7 x7Var = new x7(this);
        this.b = x7Var;
        x7Var.d(attributeSet, i);
        this.a = new z7(this);
        Context context2 = getContext();
        int[] iArr = ni1.CheckedTextView;
        a32 a32VarF = a32.f(context2, attributeSet, iArr, i);
        TypedArray typedArray = a32VarF.b;
        ViewCompat.saveAttributeDataForStyleable(this, getContext(), iArr, attributeSet, a32VarF.b, i, 0);
        try {
            int i3 = ni1.CheckedTextView_checkMarkCompat;
            if (!typedArray.hasValue(i3) || (resourceId2 = typedArray.getResourceId(i3, 0)) == 0) {
                i2 = ni1.CheckedTextView_android_checkMark;
                if (typedArray.hasValue(i2) && (resourceId = typedArray.getResourceId(i2, 0)) != 0) {
                    setCheckMarkDrawable(AppCompatResources.getDrawable(getContext(), resourceId));
                }
            } else {
                try {
                    setCheckMarkDrawable(AppCompatResources.getDrawable(getContext(), resourceId2));
                } catch (Resources.NotFoundException unused) {
                    i2 = ni1.CheckedTextView_android_checkMark;
                    if (typedArray.hasValue(i2)) {
                        setCheckMarkDrawable(AppCompatResources.getDrawable(getContext(), resourceId));
                    }
                }
            }
            int i4 = ni1.CheckedTextView_checkMarkTint;
            if (typedArray.hasValue(i4)) {
                setCheckMarkTintList(a32VarF.a(i4));
            }
            int i5 = ni1.CheckedTextView_checkMarkTintMode;
            if (typedArray.hasValue(i5)) {
                setCheckMarkTintMode(v00.c(typedArray.getInt(i5, -1), null));
            }
            a32VarF.g();
            getEmojiTextViewHelper().a(attributeSet, i);
        } catch (Throwable th) {
            a32VarF.g();
            throw th;
        }
    }

    private c9 getEmojiTextViewHelper() {
        c9 c9Var = this.d;
        if (c9Var != null) {
            return c9Var;
        }
        c9 c9Var2 = new c9(this);
        this.d = c9Var2;
        return c9Var2;
    }

    @Override // android.widget.CheckedTextView, android.widget.TextView, android.view.View
    public final void drawableStateChanged() {
        super.drawableStateChanged();
        ea eaVar = this.c;
        if (eaVar != null) {
            eaVar.b();
        }
        x7 x7Var = this.b;
        if (x7Var != null) {
            x7Var.a();
        }
        z7 z7Var = this.a;
        if (z7Var != null) {
            z7Var.a();
        }
    }

    @Override // android.widget.TextView
    public ActionMode.Callback getCustomSelectionActionModeCallback() {
        return TextViewCompat.unwrapCustomSelectionActionModeCallback(super.getCustomSelectionActionModeCallback());
    }

    public ColorStateList getSupportBackgroundTintList() {
        x7 x7Var = this.b;
        if (x7Var != null) {
            return x7Var.b();
        }
        return null;
    }

    public PorterDuff.Mode getSupportBackgroundTintMode() {
        x7 x7Var = this.b;
        if (x7Var != null) {
            return x7Var.c();
        }
        return null;
    }

    public ColorStateList getSupportCheckMarkTintList() {
        z7 z7Var = this.a;
        if (z7Var != null) {
            return z7Var.b;
        }
        return null;
    }

    public PorterDuff.Mode getSupportCheckMarkTintMode() {
        z7 z7Var = this.a;
        if (z7Var != null) {
            return z7Var.c;
        }
        return null;
    }

    @Override // defpackage.c32
    public ColorStateList getSupportCompoundDrawablesTintList() {
        return this.c.d();
    }

    @Override // defpackage.c32
    public PorterDuff.Mode getSupportCompoundDrawablesTintMode() {
        return this.c.e();
    }

    @Override // android.widget.TextView, android.view.View
    public final InputConnection onCreateInputConnection(EditorInfo editorInfo) {
        InputConnection inputConnectionOnCreateInputConnection = super.onCreateInputConnection(editorInfo);
        vo.l(editorInfo, inputConnectionOnCreateInputConnection, this);
        return inputConnectionOnCreateInputConnection;
    }

    @Override // android.widget.TextView
    public void setAllCaps(boolean z) {
        super.setAllCaps(z);
        getEmojiTextViewHelper().b(z);
    }

    @Override // android.view.View
    public void setBackgroundDrawable(Drawable drawable) {
        super.setBackgroundDrawable(drawable);
        x7 x7Var = this.b;
        if (x7Var != null) {
            x7Var.e();
        }
    }

    @Override // android.view.View
    public void setBackgroundResource(int i) {
        super.setBackgroundResource(i);
        x7 x7Var = this.b;
        if (x7Var != null) {
            x7Var.f(i);
        }
    }

    @Override // android.widget.CheckedTextView
    public void setCheckMarkDrawable(Drawable drawable) {
        super.setCheckMarkDrawable(drawable);
        z7 z7Var = this.a;
        if (z7Var != null) {
            if (z7Var.f) {
                z7Var.f = false;
            } else {
                z7Var.f = true;
                z7Var.a();
            }
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawables(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawables(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.c;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesRelative(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawablesRelative(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.c;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView
    public void setCustomSelectionActionModeCallback(ActionMode.Callback callback) {
        super.setCustomSelectionActionModeCallback(TextViewCompat.wrapCustomSelectionActionModeCallback(this, callback));
    }

    public void setEmojiCompatEnabled(boolean z) {
        getEmojiTextViewHelper().c(z);
    }

    public void setSupportBackgroundTintList(ColorStateList colorStateList) {
        x7 x7Var = this.b;
        if (x7Var != null) {
            x7Var.h(colorStateList);
        }
    }

    public void setSupportBackgroundTintMode(PorterDuff.Mode mode) {
        x7 x7Var = this.b;
        if (x7Var != null) {
            x7Var.i(mode);
        }
    }

    public void setSupportCheckMarkTintList(ColorStateList colorStateList) {
        z7 z7Var = this.a;
        if (z7Var != null) {
            z7Var.b = colorStateList;
            z7Var.d = true;
            z7Var.a();
        }
    }

    public void setSupportCheckMarkTintMode(PorterDuff.Mode mode) {
        z7 z7Var = this.a;
        if (z7Var != null) {
            z7Var.c = mode;
            z7Var.e = true;
            z7Var.a();
        }
    }

    @Override // defpackage.c32
    public void setSupportCompoundDrawablesTintList(ColorStateList colorStateList) {
        ea eaVar = this.c;
        eaVar.l(colorStateList);
        eaVar.b();
    }

    @Override // defpackage.c32
    public void setSupportCompoundDrawablesTintMode(PorterDuff.Mode mode) {
        ea eaVar = this.c;
        eaVar.m(mode);
        eaVar.b();
    }

    @Override // android.widget.TextView
    public void setTextAppearance(Context context, int i) {
        super.setTextAppearance(context, i);
        ea eaVar = this.c;
        if (eaVar != null) {
            eaVar.g(context, i);
        }
    }

    @Override // android.widget.CheckedTextView
    public void setCheckMarkDrawable(int i) {
        setCheckMarkDrawable(AppCompatResources.getDrawable(getContext(), i));
    }

    public y7(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, of1.checkedTextViewStyle);
    }
}
