package defpackage;

import android.content.Context;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Rect;
import android.text.TextPaint;
import com.google.android.material.shape.MaterialShapeDrawable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y32 extends MaterialShapeDrawable implements r12 {
    public final Paint.FontMetrics A;
    public final s12 B;
    public final p41 C;
    public final Rect D;
    public int E;
    public int F;
    public int G;
    public int H;
    public boolean I;
    public int J;
    public int K;
    public float L;
    public float M;
    public float N;
    public float O;
    public CharSequence y;
    public final Context z;

    public y32(Context context, int i) {
        super(context, null, 0, i);
        this.A = new Paint.FontMetrics();
        s12 s12Var = new s12(this);
        this.B = s12Var;
        this.C = new p41(this, (byte) 2);
        this.D = new Rect();
        this.L = 1.0f;
        this.M = 1.0f;
        this.N = 0.5f;
        this.O = 1.0f;
        this.z = context;
        float f = context.getResources().getDisplayMetrics().density;
        TextPaint textPaint = s12Var.a;
        textPaint.density = f;
        textPaint.setTextAlign(Paint.Align.CENTER);
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final void draw(Canvas canvas) {
        Canvas canvas2;
        canvas.save();
        float fH = h();
        float f = (float) (-((Math.sqrt(2.0d) * ((double) this.J)) - ((double) this.J)));
        canvas.scale(this.L, this.M, (getBounds().width() * 0.5f) + getBounds().left, (getBounds().height() * this.N) + getBounds().top);
        canvas.translate(fH, f);
        super.draw(canvas);
        if (this.y == null) {
            canvas2 = canvas;
        } else {
            Rect bounds = getBounds();
            float fCenterY = bounds.centerY();
            s12 s12Var = this.B;
            TextPaint textPaint = s12Var.a;
            Paint.FontMetrics fontMetrics = this.A;
            textPaint.getFontMetrics(fontMetrics);
            int i = (int) (fCenterY - ((fontMetrics.descent + fontMetrics.ascent) / 2.0f));
            if (s12Var.g != null) {
                textPaint.drawableState = getState();
                s12Var.g.e(this.z, s12Var.a, s12Var.b);
                textPaint.setAlpha((int) (this.O * 255.0f));
            }
            CharSequence charSequence = this.y;
            canvas2 = canvas;
            canvas2.drawText(charSequence, 0, charSequence.length(), bounds.centerX(), i, textPaint);
        }
        canvas2.restore();
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicHeight() {
        return (int) Math.max(this.B.a.getTextSize(), this.G);
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicWidth() {
        float f = this.E * 2;
        CharSequence charSequence = this.y;
        return (int) Math.max(f + (charSequence == null ? qf.HUE_RED : this.B.a(charSequence.toString())), this.F);
    }

    public final float h() {
        int i;
        Rect rect = this.D;
        if (((rect.right - getBounds().right) - this.K) - this.H < 0) {
            i = ((rect.right - getBounds().right) - this.K) - this.H;
        } else {
            if (((rect.left - getBounds().left) - this.K) + this.H <= 0) {
                return qf.HUE_RED;
            }
            i = ((rect.left - getBounds().left) - this.K) + this.H;
        }
        return i;
    }

    public final q81 i() {
        float f = -h();
        float fWidth = ((float) (((double) getBounds().width()) - (Math.sqrt(2.0d) * ((double) this.J)))) / 2.0f;
        return new q81(new xv0(this.J), Math.min(Math.max(f, -fWidth), fWidth));
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final void onBoundsChange(Rect rect) {
        super.onBoundsChange(rect);
        if (this.I) {
            setShapeAppearanceModel(getShapeAppearanceModel().toBuilder().setBottomEdge(i()).build());
        }
    }
}
