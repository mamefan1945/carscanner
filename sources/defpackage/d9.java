package defpackage;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.widget.ImageView;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.core.view.ViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d9 {
    public final ImageView a;
    public y22 b;
    public int c = 0;

    public d9(ImageView imageView) {
        this.a = imageView;
    }

    public final void a() {
        y22 y22Var;
        ImageView imageView = this.a;
        Drawable drawable = imageView.getDrawable();
        if (drawable != null) {
            v00.a(drawable);
        }
        if (drawable == null || (y22Var = this.b) == null) {
            return;
        }
        int[] drawableState = imageView.getDrawableState();
        PorterDuff.Mode mode = z8.b;
        hl1.o(drawable, y22Var, drawableState);
    }

    public final void b(AttributeSet attributeSet, int i) {
        int resourceId;
        ImageView imageView = this.a;
        Context context = imageView.getContext();
        int[] iArr = ni1.AppCompatImageView;
        a32 a32VarF = a32.f(context, attributeSet, iArr, i);
        TypedArray typedArray = a32VarF.b;
        ViewCompat.saveAttributeDataForStyleable(imageView, imageView.getContext(), iArr, attributeSet, a32VarF.b, i, 0);
        try {
            Drawable drawable = imageView.getDrawable();
            if (drawable == null && (resourceId = typedArray.getResourceId(ni1.AppCompatImageView_srcCompat, -1)) != -1 && (drawable = AppCompatResources.getDrawable(imageView.getContext(), resourceId)) != null) {
                imageView.setImageDrawable(drawable);
            }
            if (drawable != null) {
                v00.a(drawable);
            }
            int i2 = ni1.AppCompatImageView_tint;
            if (typedArray.hasValue(i2)) {
                imageView.setImageTintList(a32VarF.a(i2));
            }
            int i3 = ni1.AppCompatImageView_tintMode;
            if (typedArray.hasValue(i3)) {
                imageView.setImageTintMode(v00.c(typedArray.getInt(i3, -1), null));
            }
        } finally {
            a32VarF.g();
        }
    }

    public final void c(int i) {
        ImageView imageView = this.a;
        if (i != 0) {
            Drawable drawable = AppCompatResources.getDrawable(imageView.getContext(), i);
            if (drawable != null) {
                v00.a(drawable);
            }
            imageView.setImageDrawable(drawable);
        } else {
            imageView.setImageDrawable(null);
        }
        a();
    }
}
