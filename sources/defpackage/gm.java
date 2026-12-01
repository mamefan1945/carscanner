package defpackage;

import android.graphics.drawable.Drawable;
import android.os.Bundle;
import android.text.TextUtils;
import android.view.View;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import com.google.android.material.chip.Chip;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gm extends q70 {
    public final /* synthetic */ Chip n;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public gm(Chip chip, Chip chip2) {
        super(chip2);
        this.n = chip;
    }

    @Override // defpackage.q70
    public final int e(float f, float f2) {
        int i = Chip.t;
        Chip chip = this.n;
        im imVar = chip.a;
        if (imVar == null) {
            return 0;
        }
        Drawable drawable = imVar.M;
        return ((drawable != null ? DrawableCompat.unwrap(drawable) : null) == null || !chip.getCloseIconTouchBounds().contains(f, f2)) ? 0 : 1;
    }

    @Override // defpackage.q70
    public final void f(ArrayList arrayList) {
        im imVar;
        arrayList.add(0);
        int i = Chip.t;
        Chip chip = this.n;
        im imVar2 = chip.a;
        if (imVar2 != null) {
            Drawable drawable = imVar2.M;
            if ((drawable != null ? DrawableCompat.unwrap(drawable) : null) == null || (imVar = chip.a) == null || !imVar.L || chip.d == null) {
                return;
            }
            arrayList.add(1);
        }
    }

    @Override // defpackage.q70
    public final boolean j(int i, int i2, Bundle bundle) {
        boolean z = false;
        if (i2 == 16) {
            Chip chip = this.n;
            if (i == 0) {
                return chip.performClick();
            }
            if (i == 1) {
                chip.playSoundEffect(0);
                View.OnClickListener onClickListener = chip.d;
                if (onClickListener != null) {
                    onClickListener.onClick(chip);
                    z = true;
                }
                if (chip.p) {
                    chip.o.o(1, 1);
                }
            }
        }
        return z;
    }

    @Override // defpackage.q70
    public final void k(AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        Chip chip = this.n;
        im imVar = chip.a;
        accessibilityNodeInfoCompat.setCheckable(imVar != null && imVar.R);
        accessibilityNodeInfoCompat.setClickable(chip.isClickable());
        accessibilityNodeInfoCompat.setClassName(chip.getAccessibilityClassName());
        accessibilityNodeInfoCompat.setText(chip.getText());
    }

    @Override // defpackage.q70
    public final void l(AccessibilityNodeInfoCompat accessibilityNodeInfoCompat, int i) {
        if (i != 1) {
            accessibilityNodeInfoCompat.setContentDescription("");
            accessibilityNodeInfoCompat.setBoundsInParent(Chip.u);
            return;
        }
        Chip chip = this.n;
        CharSequence closeIconContentDescription = chip.getCloseIconContentDescription();
        if (closeIconContentDescription != null) {
            accessibilityNodeInfoCompat.setContentDescription(closeIconContentDescription);
        } else {
            CharSequence text = chip.getText();
            accessibilityNodeInfoCompat.setContentDescription(chip.getContext().getString(qh1.mtrl_chip_close_icon_content_description, TextUtils.isEmpty(text) ? "" : text).trim());
        }
        accessibilityNodeInfoCompat.setBoundsInParent(chip.getCloseIconTouchBoundsInt());
        accessibilityNodeInfoCompat.addAction(AccessibilityNodeInfoCompat.AccessibilityActionCompat.ACTION_CLICK);
        accessibilityNodeInfoCompat.setEnabled(chip.isEnabled());
    }

    @Override // defpackage.q70
    public final void m(int i, boolean z) {
        if (i == 1) {
            Chip chip = this.n;
            chip.j = z;
            chip.refreshDrawableState();
        }
    }
}
