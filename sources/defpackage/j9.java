package defpackage;

import android.content.Context;
import android.graphics.Canvas;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.widget.SeekBar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class j9 extends SeekBar {
    public final k9 a;

    public j9(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        z12.a(this, getContext());
        k9 k9Var = new k9(this);
        this.a = k9Var;
        k9Var.u(attributeSet, i);
    }

    @Override // android.widget.AbsSeekBar, android.widget.ProgressBar, android.view.View
    public final void drawableStateChanged() {
        super.drawableStateChanged();
        k9 k9Var = this.a;
        j9 j9Var = k9Var.f;
        Drawable drawable = k9Var.g;
        if (drawable != null && drawable.isStateful() && drawable.setState(j9Var.getDrawableState())) {
            j9Var.invalidateDrawable(drawable);
        }
    }

    @Override // android.widget.AbsSeekBar, android.widget.ProgressBar, android.view.View
    public final void jumpDrawablesToCurrentState() {
        super.jumpDrawablesToCurrentState();
        Drawable drawable = this.a.g;
        if (drawable != null) {
            drawable.jumpToCurrentState();
        }
    }

    @Override // android.widget.AbsSeekBar, android.widget.ProgressBar, android.view.View
    public final synchronized void onDraw(Canvas canvas) {
        super.onDraw(canvas);
        this.a.C(canvas);
    }

    public j9(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, of1.seekBarStyle);
    }
}
