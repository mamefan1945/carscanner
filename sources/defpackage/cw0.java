package defpackage;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.drawable.ColorDrawable;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.RippleDrawable;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.TextView;
import androidx.core.graphics.ColorUtils;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.ViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cw0 extends ArrayAdapter {
    public ColorStateList a;
    public ColorStateList b;
    public final /* synthetic */ dw0 c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public cw0(dw0 dw0Var, Context context, int i, String[] strArr) {
        super(context, i, strArr);
        this.c = dw0Var;
        a();
    }

    public final void a() {
        ColorStateList colorStateList;
        dw0 dw0Var = this.c;
        ColorStateList colorStateList2 = dw0Var.l;
        ColorStateList colorStateList3 = null;
        if (colorStateList2 != null) {
            int[] iArr = {R.attr.state_pressed};
            colorStateList = new ColorStateList(new int[][]{iArr, new int[0]}, new int[]{colorStateList2.getColorForState(iArr, 0), 0});
        } else {
            colorStateList = null;
        }
        this.b = colorStateList;
        if (dw0Var.k != 0 && dw0Var.l != null) {
            int[] iArr2 = {R.attr.state_hovered, -16842919};
            int[] iArr3 = {R.attr.state_selected, -16842919};
            colorStateList3 = new ColorStateList(new int[][]{iArr3, iArr2, new int[0]}, new int[]{ColorUtils.compositeColors(dw0Var.l.getColorForState(iArr3, 0), dw0Var.k), ColorUtils.compositeColors(dw0Var.l.getColorForState(iArr2, 0), dw0Var.k), dw0Var.k});
        }
        this.a = colorStateList3;
    }

    @Override // android.widget.ArrayAdapter, android.widget.Adapter
    public final View getView(int i, View view, ViewGroup viewGroup) {
        View view2 = super.getView(i, view, viewGroup);
        if (view2 instanceof TextView) {
            TextView textView = (TextView) view2;
            dw0 dw0Var = this.c;
            Drawable rippleDrawable = null;
            if (dw0Var.getText().toString().contentEquals(textView.getText()) && dw0Var.k != 0) {
                ColorDrawable colorDrawable = new ColorDrawable(dw0Var.k);
                if (this.b != null) {
                    DrawableCompat.setTintList(colorDrawable, this.a);
                    rippleDrawable = new RippleDrawable(this.b, colorDrawable, null);
                } else {
                    rippleDrawable = colorDrawable;
                }
            }
            ViewCompat.setBackground(textView, rippleDrawable);
        }
        return view2;
    }
}
