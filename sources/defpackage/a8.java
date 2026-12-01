package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.widget.CompoundButton;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.ViewCompat;
import androidx.core.widget.CompoundButtonCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a8 {
    public final CompoundButton a;
    public ColorStateList b = null;
    public PorterDuff.Mode c = null;
    public boolean d = false;
    public boolean e = false;
    public boolean f;

    public a8(CompoundButton compoundButton) {
        this.a = compoundButton;
    }

    public final void a() {
        CompoundButton compoundButton = this.a;
        Drawable buttonDrawable = CompoundButtonCompat.getButtonDrawable(compoundButton);
        if (buttonDrawable != null) {
            if (this.d || this.e) {
                Drawable drawableMutate = DrawableCompat.wrap(buttonDrawable).mutate();
                if (this.d) {
                    DrawableCompat.setTintList(drawableMutate, this.b);
                }
                if (this.e) {
                    DrawableCompat.setTintMode(drawableMutate, this.c);
                }
                if (drawableMutate.isStateful()) {
                    drawableMutate.setState(compoundButton.getDrawableState());
                }
                compoundButton.setButtonDrawable(drawableMutate);
            }
        }
    }

    public final void b(AttributeSet attributeSet, int i) {
        int i2;
        int resourceId;
        int resourceId2;
        CompoundButton compoundButton = this.a;
        Context context = compoundButton.getContext();
        int[] iArr = ni1.CompoundButton;
        a32 a32VarF = a32.f(context, attributeSet, iArr, i);
        TypedArray typedArray = a32VarF.b;
        ViewCompat.saveAttributeDataForStyleable(compoundButton, compoundButton.getContext(), iArr, attributeSet, a32VarF.b, i, 0);
        try {
            int i3 = ni1.CompoundButton_buttonCompat;
            if (!typedArray.hasValue(i3) || (resourceId2 = typedArray.getResourceId(i3, 0)) == 0) {
                i2 = ni1.CompoundButton_android_button;
                if (typedArray.hasValue(i2) && (resourceId = typedArray.getResourceId(i2, 0)) != 0) {
                    compoundButton.setButtonDrawable(AppCompatResources.getDrawable(compoundButton.getContext(), resourceId));
                }
            } else {
                try {
                    compoundButton.setButtonDrawable(AppCompatResources.getDrawable(compoundButton.getContext(), resourceId2));
                } catch (Resources.NotFoundException unused) {
                    i2 = ni1.CompoundButton_android_button;
                    if (typedArray.hasValue(i2)) {
                        compoundButton.setButtonDrawable(AppCompatResources.getDrawable(compoundButton.getContext(), resourceId));
                    }
                }
            }
            int i4 = ni1.CompoundButton_buttonTint;
            if (typedArray.hasValue(i4)) {
                CompoundButtonCompat.setButtonTintList(compoundButton, a32VarF.a(i4));
            }
            int i5 = ni1.CompoundButton_buttonTintMode;
            if (typedArray.hasValue(i5)) {
                CompoundButtonCompat.setButtonTintMode(compoundButton, v00.c(typedArray.getInt(i5, -1), null));
            }
        } finally {
            a32VarF.g();
        }
    }
}
