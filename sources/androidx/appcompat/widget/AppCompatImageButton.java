package androidx.appcompat.widget;

import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.Bitmap;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.RippleDrawable;
import android.net.Uri;
import android.util.AttributeSet;
import android.widget.ImageButton;
import android.widget.ImageView;
import defpackage.d9;
import defpackage.of1;
import defpackage.x22;
import defpackage.x7;
import defpackage.y22;
import defpackage.z12;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AppCompatImageButton extends ImageButton {
    public final x7 a;
    public final d9 b;
    public boolean c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public AppCompatImageButton(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        x22.a(context);
        this.c = false;
        z12.a(this, getContext());
        x7 x7Var = new x7(this);
        this.a = x7Var;
        x7Var.d(attributeSet, i);
        d9 d9Var = new d9(this);
        this.b = d9Var;
        d9Var.b(attributeSet, i);
    }

    @Override // android.widget.ImageView, android.view.View
    public final void drawableStateChanged() {
        super.drawableStateChanged();
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.a();
        }
        d9 d9Var = this.b;
        if (d9Var != null) {
            d9Var.a();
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

    public ColorStateList getSupportImageTintList() {
        y22 y22Var;
        d9 d9Var = this.b;
        if (d9Var == null || (y22Var = d9Var.b) == null) {
            return null;
        }
        return y22Var.mTintList;
    }

    public PorterDuff.Mode getSupportImageTintMode() {
        y22 y22Var;
        d9 d9Var = this.b;
        if (d9Var == null || (y22Var = d9Var.b) == null) {
            return null;
        }
        return y22Var.mTintMode;
    }

    @Override // android.widget.ImageView, android.view.View
    public final boolean hasOverlappingRendering() {
        return !(this.b.a.getBackground() instanceof RippleDrawable) && super.hasOverlappingRendering();
    }

    @Override // android.view.View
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

    @Override // android.widget.ImageView
    public void setImageBitmap(Bitmap bitmap) {
        super.setImageBitmap(bitmap);
        d9 d9Var = this.b;
        if (d9Var != null) {
            d9Var.a();
        }
    }

    @Override // android.widget.ImageView
    public void setImageDrawable(Drawable drawable) {
        d9 d9Var = this.b;
        if (d9Var != null && drawable != null && !this.c) {
            d9Var.c = drawable.getLevel();
        }
        super.setImageDrawable(drawable);
        if (d9Var != null) {
            d9Var.a();
            if (this.c) {
                return;
            }
            ImageView imageView = d9Var.a;
            if (imageView.getDrawable() != null) {
                imageView.getDrawable().setLevel(d9Var.c);
            }
        }
    }

    @Override // android.widget.ImageView
    public void setImageLevel(int i) {
        super.setImageLevel(i);
        this.c = true;
    }

    @Override // android.widget.ImageView
    public void setImageResource(int i) {
        this.b.c(i);
    }

    @Override // android.widget.ImageView
    public void setImageURI(Uri uri) {
        super.setImageURI(uri);
        d9 d9Var = this.b;
        if (d9Var != null) {
            d9Var.a();
        }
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

    public void setSupportImageTintList(ColorStateList colorStateList) {
        d9 d9Var = this.b;
        if (d9Var != null) {
            y22 y22Var = d9Var.b;
            if (y22Var == null) {
                y22Var = new y22();
                d9Var.b = y22Var;
            }
            y22Var.mTintList = colorStateList;
            y22Var.mHasTintList = true;
            d9Var.a();
        }
    }

    public void setSupportImageTintMode(PorterDuff.Mode mode) {
        d9 d9Var = this.b;
        if (d9Var != null) {
            y22 y22Var = d9Var.b;
            if (y22Var == null) {
                y22Var = new y22();
                d9Var.b = y22Var;
            }
            y22Var.mTintMode = mode;
            y22Var.mHasTintMode = true;
            d9Var.a();
        }
    }

    public AppCompatImageButton(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, of1.imageButtonStyle);
    }

    public AppCompatImageButton(Context context) {
        this(context, null);
    }
}
