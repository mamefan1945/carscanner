package defpackage;

import android.content.Context;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.view.ViewTreeObserver;
import android.widget.ListAdapter;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s9 extends bt0 implements u9 {
    public CharSequence D;
    public p9 E;
    public final Rect F;
    public int G;
    public final /* synthetic */ v9 H;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public s9(v9 v9Var, Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i, 0);
        this.H = v9Var;
        this.F = new Rect();
        this.o = v9Var;
        this.y = true;
        this.z.setFocusable(true);
        this.p = new q9(this, (byte) 0);
    }

    @Override // defpackage.u9
    public final CharSequence f() {
        return this.D;
    }

    @Override // defpackage.u9
    public final void j(CharSequence charSequence) {
        this.D = charSequence;
    }

    @Override // defpackage.u9
    public final void l(int i) {
        this.G = i;
    }

    @Override // defpackage.u9
    public final void m(int i, int i2) {
        ViewTreeObserver viewTreeObserver;
        f9 f9Var = this.z;
        boolean zIsShowing = f9Var.isShowing();
        r();
        f9Var.setInputMethodMode(2);
        b();
        l10 l10Var = this.c;
        byte b = 1;
        l10Var.setChoiceMode(1);
        l10Var.setTextDirection(i);
        l10Var.setTextAlignment(i2);
        v9 v9Var = this.H;
        int selectedItemPosition = v9Var.getSelectedItemPosition();
        l10 l10Var2 = this.c;
        if (f9Var.isShowing() && l10Var2 != null) {
            l10Var2.setListSelectionHidden(false);
            l10Var2.setSelection(selectedItemPosition);
            if (l10Var2.getChoiceMode() != 0) {
                l10Var2.setItemChecked(selectedItemPosition, true);
            }
        }
        if (zIsShowing || (viewTreeObserver = v9Var.getViewTreeObserver()) == null) {
            return;
        }
        m9 m9Var = new m9(this, b);
        viewTreeObserver.addOnGlobalLayoutListener(m9Var);
        f9Var.setOnDismissListener(new r9(this, m9Var));
    }

    @Override // defpackage.bt0, defpackage.u9
    public final void o(ListAdapter listAdapter) {
        super.o(listAdapter);
        this.E = (p9) listAdapter;
    }

    public final void r() {
        int i;
        f9 f9Var = this.z;
        Drawable background = f9Var.getBackground();
        v9 v9Var = this.H;
        Rect rect = v9Var.h;
        if (background != null) {
            background.getPadding(rect);
            boolean z = wd2.a;
            i = v9Var.getLayoutDirection() == 1 ? rect.right : -rect.left;
        } else {
            i = 0;
            rect.right = 0;
            rect.left = 0;
        }
        int paddingLeft = v9Var.getPaddingLeft();
        int paddingRight = v9Var.getPaddingRight();
        int width = v9Var.getWidth();
        int i2 = v9Var.g;
        if (i2 == -2) {
            int iA = v9Var.a(this.E, f9Var.getBackground());
            int i3 = (v9Var.getContext().getResources().getDisplayMetrics().widthPixels - rect.left) - rect.right;
            if (iA > i3) {
                iA = i3;
            }
            q(Math.max(iA, (width - paddingLeft) - paddingRight));
        } else if (i2 == -1) {
            q((width - paddingLeft) - paddingRight);
        } else {
            q(i2);
        }
        boolean z2 = wd2.a;
        this.f = v9Var.getLayoutDirection() == 1 ? (((width - paddingRight) - this.e) - this.G) + i : paddingLeft + this.G + i;
    }
}
