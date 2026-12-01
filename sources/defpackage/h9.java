package defpackage;

import android.content.Context;
import android.graphics.Bitmap;
import android.util.AttributeSet;
import android.view.View;
import android.widget.AbsSeekBar;
import android.widget.RatingBar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class h9 extends RatingBar {
    public final g9 a;

    public h9(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        z12.a(this, getContext());
        g9 g9Var = new g9((AbsSeekBar) this);
        this.a = g9Var;
        g9Var.u(attributeSet, i);
    }

    @Override // android.widget.RatingBar, android.widget.AbsSeekBar, android.widget.ProgressBar, android.view.View
    public final synchronized void onMeasure(int i, int i2) {
        super.onMeasure(i, i2);
        Bitmap bitmap = (Bitmap) this.a.c;
        if (bitmap != null) {
            setMeasuredDimension(View.resolveSizeAndState(bitmap.getWidth() * getNumStars(), i, 0), getMeasuredHeight());
        }
    }

    public h9(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, of1.ratingBarStyle);
    }
}
