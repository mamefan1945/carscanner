package defpackage;

import android.graphics.Matrix;
import android.graphics.Path;
import android.graphics.PointF;
import android.graphics.RectF;
import com.google.android.material.shape.CornerSize;
import com.google.android.material.shape.CornerTreatment;
import com.google.android.material.shape.EdgeTreatment;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;
import com.google.android.material.shape.ShapePath;
import com.google.android.material.shape.a;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pt1 {
    public final ShapePath[] a = new ShapePath[4];
    public final Matrix[] b = new Matrix[4];
    public final Matrix[] c = new Matrix[4];
    public final PointF d = new PointF();
    public final Path e = new Path();
    public final Path f = new Path();
    public final ShapePath g = new ShapePath();
    public final float[] h = new float[2];
    public final float[] i = new float[2];
    public final Path j = new Path();
    public final Path k = new Path();
    public boolean l = true;

    public pt1() {
        for (int i = 0; i < 4; i++) {
            this.a[i] = new ShapePath();
            this.b[i] = new Matrix();
            this.c[i] = new Matrix();
        }
    }

    public final void a(ShapeAppearanceModel shapeAppearanceModel, float f, RectF rectF, a aVar, Path path) {
        Matrix[] matrixArr;
        float[] fArr;
        int i;
        ShapePath[] shapePathArr;
        Matrix[] matrixArr2;
        EdgeTreatment bottomEdge;
        CornerSize bottomRightCornerSize;
        CornerTreatment bottomRightCorner;
        pt1 pt1Var = this;
        a aVar2 = aVar;
        path.rewind();
        Path path2 = pt1Var.e;
        path2.rewind();
        Path path3 = pt1Var.f;
        path3.rewind();
        path3.addRect(rectF, Path.Direction.CW);
        int i2 = 0;
        while (true) {
            matrixArr = pt1Var.c;
            fArr = pt1Var.h;
            shapePathArr = pt1Var.a;
            matrixArr2 = pt1Var.b;
            if (i2 >= 4) {
                break;
            }
            if (i2 == 1) {
                bottomRightCornerSize = shapeAppearanceModel.getBottomRightCornerSize();
            } else if (i2 != 2) {
                bottomRightCornerSize = i2 != 3 ? shapeAppearanceModel.getTopRightCornerSize() : shapeAppearanceModel.getTopLeftCornerSize();
            } else {
                bottomRightCornerSize = shapeAppearanceModel.getBottomLeftCornerSize();
            }
            if (i2 == 1) {
                bottomRightCorner = shapeAppearanceModel.getBottomRightCorner();
            } else if (i2 != 2) {
                bottomRightCorner = i2 != 3 ? shapeAppearanceModel.getTopRightCorner() : shapeAppearanceModel.getTopLeftCorner();
            } else {
                bottomRightCorner = shapeAppearanceModel.getBottomLeftCorner();
            }
            bottomRightCorner.getCornerPath(shapePathArr[i2], 90.0f, f, rectF, bottomRightCornerSize);
            int i3 = i2 + 1;
            float f2 = (i3 % 4) * 90;
            matrixArr2[i2].reset();
            PointF pointF = pt1Var.d;
            if (i2 == 1) {
                pointF.set(rectF.right, rectF.bottom);
            } else if (i2 == 2) {
                pointF.set(rectF.left, rectF.bottom);
            } else if (i2 != 3) {
                pointF.set(rectF.right, rectF.top);
            } else {
                pointF.set(rectF.left, rectF.top);
            }
            matrixArr2[i2].setTranslate(pointF.x, pointF.y);
            matrixArr2[i2].preRotate(f2);
            ShapePath shapePath = shapePathArr[i2];
            fArr[0] = shapePath.endX;
            fArr[1] = shapePath.endY;
            matrixArr2[i2].mapPoints(fArr);
            matrixArr[i2].reset();
            matrixArr[i2].setTranslate(fArr[0], fArr[1]);
            matrixArr[i2].preRotate(f2);
            i2 = i3;
        }
        int i4 = 1;
        int i5 = 0;
        for (i = 4; i5 < i; i = 4) {
            ShapePath shapePath2 = shapePathArr[i5];
            fArr[0] = shapePath2.startX;
            fArr[i4] = shapePath2.startY;
            matrixArr2[i5].mapPoints(fArr);
            if (i5 == 0) {
                path.moveTo(fArr[0], fArr[i4]);
            } else {
                path.lineTo(fArr[0], fArr[i4]);
            }
            shapePathArr[i5].applyToPath(matrixArr2[i5], path);
            if (aVar2 != null) {
                ShapePath shapePath3 = shapePathArr[i5];
                Matrix matrix = matrixArr2[i5];
                MaterialShapeDrawable materialShapeDrawable = aVar2.a;
                materialShapeDrawable.d.set(i5, shapePath3.c);
                zt1[] zt1VarArr = materialShapeDrawable.b;
                shapePath3.a(shapePath3.endShadowAngle);
                zt1VarArr[i5] = new qt1(new ArrayList(shapePath3.b), new Matrix(matrix));
            }
            int i6 = i5 + 1;
            int i7 = i6 % 4;
            ShapePath shapePath4 = shapePathArr[i5];
            fArr[0] = shapePath4.endX;
            fArr[i4] = shapePath4.endY;
            matrixArr2[i5].mapPoints(fArr);
            ShapePath shapePath5 = shapePathArr[i7];
            float f3 = shapePath5.startX;
            float[] fArr2 = pt1Var.i;
            fArr2[0] = f3;
            fArr2[i4] = shapePath5.startY;
            matrixArr2[i7].mapPoints(fArr2);
            int i8 = i4;
            float fMax = Math.max(((float) Math.hypot(fArr[0] - fArr2[0], fArr[i8] - fArr2[i8])) - 0.001f, qf.HUE_RED);
            ShapePath shapePath6 = shapePathArr[i5];
            fArr[0] = shapePath6.endX;
            fArr[i8] = shapePath6.endY;
            matrixArr2[i5].mapPoints(fArr);
            float fAbs = (i5 == i8 || i5 == 3) ? Math.abs(rectF.centerX() - fArr[0]) : Math.abs(rectF.centerY() - fArr[i8]);
            ShapePath shapePath7 = pt1Var.g;
            shapePath7.reset(qf.HUE_RED, qf.HUE_RED);
            if (i5 == 1) {
                bottomEdge = shapeAppearanceModel.getBottomEdge();
            } else if (i5 != 2) {
                bottomEdge = i5 != 3 ? shapeAppearanceModel.getRightEdge() : shapeAppearanceModel.getTopEdge();
            } else {
                bottomEdge = shapeAppearanceModel.getLeftEdge();
            }
            bottomEdge.getEdgePath(fMax, fAbs, f, shapePath7);
            Path path4 = pt1Var.j;
            path4.reset();
            shapePath7.applyToPath(matrixArr[i5], path4);
            if (pt1Var.l && (bottomEdge.a() || pt1Var.b(path4, i5) || pt1Var.b(path4, i7))) {
                path4.op(path4, path3, Path.Op.DIFFERENCE);
                fArr[0] = shapePath7.startX;
                fArr[1] = shapePath7.startY;
                matrixArr[i5].mapPoints(fArr);
                path2.moveTo(fArr[0], fArr[1]);
                shapePath7.applyToPath(matrixArr[i5], path2);
            } else {
                shapePath7.applyToPath(matrixArr[i5], path);
            }
            if (aVar != null) {
                Matrix matrix2 = matrixArr[i5];
                aVar2 = aVar;
                MaterialShapeDrawable materialShapeDrawable2 = aVar2.a;
                materialShapeDrawable2.d.set(i5 + 4, shapePath7.c);
                zt1[] zt1VarArr2 = materialShapeDrawable2.c;
                shapePath7.a(shapePath7.endShadowAngle);
                zt1VarArr2[i5] = new qt1(new ArrayList(shapePath7.b), new Matrix(matrix2));
            } else {
                aVar2 = aVar;
            }
            pt1Var = this;
            i5 = i6;
            i4 = 1;
        }
        path.close();
        path2.close();
        if (path2.isEmpty()) {
            return;
        }
        path.op(path2, Path.Op.UNION);
    }

    public final boolean b(Path path, int i) {
        Path path2 = this.k;
        path2.reset();
        this.a[i].applyToPath(this.b[i], path2);
        RectF rectF = new RectF();
        path.computeBounds(rectF, true);
        path2.computeBounds(rectF, true);
        path.op(path2, Path.Op.INTERSECT);
        path.computeBounds(rectF, true);
        return !rectF.isEmpty() || (rectF.width() > 1.0f && rectF.height() > 1.0f);
    }
}
