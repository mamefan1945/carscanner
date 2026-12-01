package androidx.vectordrawable.graphics.drawable;

import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Matrix;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.PathMeasure;
import android.graphics.PorterDuff;
import android.graphics.Shader;
import androidx.core.view.ViewCompat;
import defpackage.ha2;
import defpackage.ia2;
import defpackage.ib;
import defpackage.ja2;
import defpackage.ka2;
import defpackage.p11;
import defpackage.qf;
import defpackage.ra1;
import defpackage.sa1;
import defpackage.up;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e {
    public static final Matrix p = new Matrix();
    public final Path a;
    public final Path b;
    public final Matrix c;
    public Paint d;
    public Paint e;
    public PathMeasure f;
    public final ja2 g;
    public float h;
    public float i;
    public float j;
    public float k;
    public int l;
    public String m;
    public Boolean n;
    public final ib o;

    public e(e eVar) {
        this.c = new Matrix();
        this.h = qf.HUE_RED;
        this.i = qf.HUE_RED;
        this.j = qf.HUE_RED;
        this.k = qf.HUE_RED;
        this.l = p11.ACTION_MASK;
        this.m = null;
        this.n = null;
        ib ibVar = new ib(0);
        this.o = ibVar;
        this.g = new ja2(eVar.g, ibVar);
        this.a = new Path(eVar.a);
        this.b = new Path(eVar.b);
        this.h = eVar.h;
        this.i = eVar.i;
        this.j = eVar.j;
        this.k = eVar.k;
        this.l = eVar.l;
        this.m = eVar.m;
        String str = eVar.m;
        if (str != null) {
            ibVar.put(str, this);
        }
        this.n = eVar.n;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void a(ja2 ja2Var, Matrix matrix, Canvas canvas, int i, int i2) {
        int i3;
        float f;
        int i4;
        Matrix matrix2 = ja2Var.a;
        ArrayList arrayList = ja2Var.b;
        matrix2.set(matrix);
        Matrix matrix3 = ja2Var.a;
        matrix3.preConcat(ja2Var.j);
        canvas.save();
        char c = 0;
        int i5 = 0;
        while (i5 < arrayList.size()) {
            ka2 ka2Var = (ka2) arrayList.get(i5);
            if (ka2Var instanceof ja2) {
                a((ja2) ka2Var, matrix3, canvas, i, i2);
            } else {
                if (ka2Var instanceof d) {
                    d dVar = (d) ka2Var;
                    float f2 = i / this.j;
                    float f3 = i2 / this.k;
                    float fMin = Math.min(f2, f3);
                    Matrix matrix4 = this.c;
                    matrix4.set(matrix3);
                    matrix4.postScale(f2, f3);
                    float[] fArr = {qf.HUE_RED, 1.0f, 1.0f, qf.HUE_RED};
                    matrix3.mapVectors(fArr);
                    float fHypot = (float) Math.hypot(fArr[c], fArr[1]);
                    boolean z = c;
                    i3 = i5;
                    float fHypot2 = (float) Math.hypot(fArr[2], fArr[3]);
                    float f4 = (fArr[z ? 1 : 0] * fArr[3]) - (fArr[1] * fArr[2]);
                    float fMax = Math.max(fHypot, fHypot2);
                    float fAbs = fMax > qf.HUE_RED ? Math.abs(f4) / fMax : 0.0f;
                    if (fAbs != qf.HUE_RED) {
                        Path path = this.a;
                        path.reset();
                        ra1[] ra1VarArr = dVar.mNodes;
                        if (ra1VarArr != null) {
                            sa1.f(ra1VarArr, path);
                        }
                        Path path2 = this.b;
                        path2.reset();
                        if (dVar instanceof ha2) {
                            path2.setFillType(dVar.b == 0 ? Path.FillType.WINDING : Path.FillType.EVEN_ODD);
                            path2.addPath(path, matrix4);
                            canvas.clipPath(path2);
                        } else {
                            ia2 ia2Var = (ia2) dVar;
                            float f5 = ia2Var.h;
                            if (f5 != qf.HUE_RED || ia2Var.i != 1.0f) {
                                float f6 = ia2Var.j;
                                float f7 = (f5 + f6) % 1.0f;
                                float f8 = (ia2Var.i + f6) % 1.0f;
                                PathMeasure pathMeasure = this.f;
                                PathMeasure pathMeasure2 = pathMeasure;
                                if (pathMeasure == null) {
                                    PathMeasure pathMeasure3 = new PathMeasure();
                                    this.f = pathMeasure3;
                                    pathMeasure2 = pathMeasure3;
                                }
                                pathMeasure2.setPath(path, z);
                                float length = this.f.getLength();
                                float f9 = f7 * length;
                                float f10 = f8 * length;
                                path.reset();
                                PathMeasure pathMeasure4 = this.f;
                                if (f9 > f10) {
                                    pathMeasure4.getSegment(f9, length, path, true);
                                    PathMeasure pathMeasure5 = this.f;
                                    f = qf.HUE_RED;
                                    pathMeasure5.getSegment(qf.HUE_RED, f10, path, true);
                                } else {
                                    f = 0.0f;
                                    pathMeasure4.getSegment(f9, f10, path, true);
                                }
                                path.rLineTo(f, f);
                            }
                            path2.addPath(path, matrix4);
                            up upVar = ia2Var.e;
                            float f11 = 255.0f;
                            if (upVar.a == null && upVar.c == 0) {
                                f11 = 255.0f;
                                i4 = ViewCompat.MEASURED_SIZE_MASK;
                            } else {
                                if (this.e == null) {
                                    i4 = ViewCompat.MEASURED_SIZE_MASK;
                                    Paint paint = new Paint(1);
                                    this.e = paint;
                                    paint.setStyle(Paint.Style.FILL);
                                } else {
                                    i4 = ViewCompat.MEASURED_SIZE_MASK;
                                }
                                Paint paint2 = this.e;
                                Shader shader = upVar.a;
                                if (shader != null) {
                                    shader.setLocalMatrix(matrix4);
                                    paint2.setShader(shader);
                                    paint2.setAlpha(Math.round(ia2Var.g * 255.0f));
                                } else {
                                    paint2.setShader(null);
                                    paint2.setAlpha(p11.ACTION_MASK);
                                    int i6 = upVar.c;
                                    float f12 = ia2Var.g;
                                    PorterDuff.Mode mode = VectorDrawableCompat.j;
                                    paint2.setColor((i6 & i4) | (((int) (Color.alpha(i6) * f12)) << 24));
                                }
                                paint2.setColorFilter(null);
                                path2.setFillType(ia2Var.b == 0 ? Path.FillType.WINDING : Path.FillType.EVEN_ODD);
                                canvas.drawPath(path2, paint2);
                            }
                            up upVar2 = ia2Var.c;
                            if (upVar2.a != null || upVar2.c != 0) {
                                if (this.d == null) {
                                    Paint paint3 = new Paint(1);
                                    this.d = paint3;
                                    paint3.setStyle(Paint.Style.STROKE);
                                }
                                Paint paint4 = this.d;
                                Paint.Join join = ia2Var.l;
                                if (join != null) {
                                    paint4.setStrokeJoin(join);
                                }
                                Paint.Cap cap = ia2Var.k;
                                if (cap != null) {
                                    paint4.setStrokeCap(cap);
                                }
                                paint4.setStrokeMiter(ia2Var.m);
                                Shader shader2 = upVar2.a;
                                if (shader2 != null) {
                                    shader2.setLocalMatrix(matrix4);
                                    paint4.setShader(shader2);
                                    paint4.setAlpha(Math.round(ia2Var.f * f11));
                                } else {
                                    paint4.setShader(null);
                                    paint4.setAlpha(p11.ACTION_MASK);
                                    int i7 = upVar2.c;
                                    float f13 = ia2Var.f;
                                    PorterDuff.Mode mode2 = VectorDrawableCompat.j;
                                    paint4.setColor((i7 & i4) | (((int) (Color.alpha(i7) * f13)) << 24));
                                }
                                paint4.setColorFilter(null);
                                paint4.setStrokeWidth(ia2Var.d * fMin * fAbs);
                                canvas.drawPath(path2, paint4);
                            }
                        }
                    }
                }
                i5 = i3 + 1;
                c = 0;
            }
            i3 = i5;
            i5 = i3 + 1;
            c = 0;
        }
        canvas.restore();
    }

    public float getAlpha() {
        return getRootAlpha() / 255.0f;
    }

    public int getRootAlpha() {
        return this.l;
    }

    public void setAlpha(float f) {
        setRootAlpha((int) (f * 255.0f));
    }

    public void setRootAlpha(int i) {
        this.l = i;
    }

    public e() {
        this.c = new Matrix();
        this.h = qf.HUE_RED;
        this.i = qf.HUE_RED;
        this.j = qf.HUE_RED;
        this.k = qf.HUE_RED;
        this.l = p11.ACTION_MASK;
        this.m = null;
        this.n = null;
        this.o = new ib(0);
        this.g = new ja2();
        this.a = new Path();
        this.b = new Path();
    }
}
