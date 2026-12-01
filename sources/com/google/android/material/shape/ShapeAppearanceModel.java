package com.google.android.material.shape;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.RectF;
import android.util.AttributeSet;
import android.util.TypedValue;
import android.view.ContextThemeWrapper;
import defpackage.di1;
import defpackage.dv;
import defpackage.e03;
import defpackage.g;
import defpackage.pk1;
import defpackage.qf;
import defpackage.ym1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ShapeAppearanceModel {
    public static final CornerSize PILL = new pk1(0.5f);
    public CornerTreatment a;
    public CornerTreatment b;
    public CornerTreatment c;
    public CornerTreatment d;
    public final CornerSize e;
    public final CornerSize f;
    public final CornerSize g;
    public final CornerSize h;
    public EdgeTreatment i;
    public EdgeTreatment j;
    public EdgeTreatment k;
    public EdgeTreatment l;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface CornerSizeUnaryOperator {
        CornerSize apply(CornerSize cornerSize);
    }

    public ShapeAppearanceModel() {
        this.a = new ym1();
        this.b = new ym1();
        this.c = new ym1();
        this.d = new ym1();
        this.e = new g(qf.HUE_RED);
        this.f = new g(qf.HUE_RED);
        this.g = new g(qf.HUE_RED);
        this.h = new g(qf.HUE_RED);
        this.i = new EdgeTreatment();
        this.j = new EdgeTreatment();
        this.k = new EdgeTreatment();
        this.l = new EdgeTreatment();
    }

    public static CornerSize a(TypedArray typedArray, int i, CornerSize cornerSize) {
        TypedValue typedValuePeekValue = typedArray.peekValue(i);
        if (typedValuePeekValue != null) {
            int i2 = typedValuePeekValue.type;
            if (i2 == 5) {
                return new g(TypedValue.complexToDimensionPixelSize(typedValuePeekValue.data, typedArray.getResources().getDisplayMetrics()));
            }
            if (i2 == 6) {
                return new pk1(typedValuePeekValue.getFraction(1.0f, 1.0f));
            }
        }
        return cornerSize;
    }

    private static Builder builder(Context context, int i, int i2, CornerSize cornerSize) {
        ContextThemeWrapper contextThemeWrapper = new ContextThemeWrapper(context, i);
        if (i2 != 0) {
            contextThemeWrapper = new ContextThemeWrapper(contextThemeWrapper, i2);
        }
        TypedArray typedArrayObtainStyledAttributes = contextThemeWrapper.obtainStyledAttributes(di1.ShapeAppearance);
        try {
            int i3 = typedArrayObtainStyledAttributes.getInt(di1.ShapeAppearance_cornerFamily, 0);
            int i4 = typedArrayObtainStyledAttributes.getInt(di1.ShapeAppearance_cornerFamilyTopLeft, i3);
            int i5 = typedArrayObtainStyledAttributes.getInt(di1.ShapeAppearance_cornerFamilyTopRight, i3);
            int i6 = typedArrayObtainStyledAttributes.getInt(di1.ShapeAppearance_cornerFamilyBottomRight, i3);
            int i7 = typedArrayObtainStyledAttributes.getInt(di1.ShapeAppearance_cornerFamilyBottomLeft, i3);
            CornerSize cornerSizeA = a(typedArrayObtainStyledAttributes, di1.ShapeAppearance_cornerSize, cornerSize);
            CornerSize cornerSizeA2 = a(typedArrayObtainStyledAttributes, di1.ShapeAppearance_cornerSizeTopLeft, cornerSizeA);
            CornerSize cornerSizeA3 = a(typedArrayObtainStyledAttributes, di1.ShapeAppearance_cornerSizeTopRight, cornerSizeA);
            CornerSize cornerSizeA4 = a(typedArrayObtainStyledAttributes, di1.ShapeAppearance_cornerSizeBottomRight, cornerSizeA);
            return new Builder().setTopLeftCorner(i4, cornerSizeA2).setTopRightCorner(i5, cornerSizeA3).setBottomRightCorner(i6, cornerSizeA4).setBottomLeftCorner(i7, a(typedArrayObtainStyledAttributes, di1.ShapeAppearance_cornerSizeBottomLeft, cornerSizeA));
        } finally {
            typedArrayObtainStyledAttributes.recycle();
        }
    }

    public EdgeTreatment getBottomEdge() {
        return this.k;
    }

    public CornerTreatment getBottomLeftCorner() {
        return this.d;
    }

    public CornerSize getBottomLeftCornerSize() {
        return this.h;
    }

    public CornerTreatment getBottomRightCorner() {
        return this.c;
    }

    public CornerSize getBottomRightCornerSize() {
        return this.g;
    }

    public EdgeTreatment getLeftEdge() {
        return this.l;
    }

    public EdgeTreatment getRightEdge() {
        return this.j;
    }

    public EdgeTreatment getTopEdge() {
        return this.i;
    }

    public CornerTreatment getTopLeftCorner() {
        return this.a;
    }

    public CornerSize getTopLeftCornerSize() {
        return this.e;
    }

    public CornerTreatment getTopRightCorner() {
        return this.b;
    }

    public CornerSize getTopRightCornerSize() {
        return this.f;
    }

    public boolean isRoundRect(RectF rectF) {
        boolean z = this.l.getClass().equals(EdgeTreatment.class) && this.j.getClass().equals(EdgeTreatment.class) && this.i.getClass().equals(EdgeTreatment.class) && this.k.getClass().equals(EdgeTreatment.class);
        float cornerSize = this.e.getCornerSize(rectF);
        return z && ((this.f.getCornerSize(rectF) > cornerSize ? 1 : (this.f.getCornerSize(rectF) == cornerSize ? 0 : -1)) == 0 && (this.h.getCornerSize(rectF) > cornerSize ? 1 : (this.h.getCornerSize(rectF) == cornerSize ? 0 : -1)) == 0 && (this.g.getCornerSize(rectF) > cornerSize ? 1 : (this.g.getCornerSize(rectF) == cornerSize ? 0 : -1)) == 0) && ((this.b instanceof ym1) && (this.a instanceof ym1) && (this.c instanceof ym1) && (this.d instanceof ym1));
    }

    public Builder toBuilder() {
        return new Builder(this);
    }

    public ShapeAppearanceModel withCornerSize(float f) {
        return toBuilder().setAllCornerSizes(f).build();
    }

    public ShapeAppearanceModel withTransformedCornerSizes(CornerSizeUnaryOperator cornerSizeUnaryOperator) {
        return toBuilder().setTopLeftCornerSize(cornerSizeUnaryOperator.apply(getTopLeftCornerSize())).setTopRightCornerSize(cornerSizeUnaryOperator.apply(getTopRightCornerSize())).setBottomLeftCornerSize(cornerSizeUnaryOperator.apply(getBottomLeftCornerSize())).setBottomRightCornerSize(cornerSizeUnaryOperator.apply(getBottomRightCornerSize())).build();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public CornerTreatment a;
        public CornerTreatment b;
        public CornerTreatment c;
        public CornerTreatment d;
        public CornerSize e;
        public CornerSize f;
        public CornerSize g;
        public CornerSize h;
        public EdgeTreatment i;
        public EdgeTreatment j;
        public EdgeTreatment k;
        public EdgeTreatment l;

        public Builder(ShapeAppearanceModel shapeAppearanceModel) {
            this.a = new ym1();
            this.b = new ym1();
            this.c = new ym1();
            this.d = new ym1();
            this.e = new g(qf.HUE_RED);
            this.f = new g(qf.HUE_RED);
            this.g = new g(qf.HUE_RED);
            this.h = new g(qf.HUE_RED);
            this.i = new EdgeTreatment();
            this.j = new EdgeTreatment();
            this.k = new EdgeTreatment();
            this.l = new EdgeTreatment();
            this.a = shapeAppearanceModel.a;
            this.b = shapeAppearanceModel.b;
            this.c = shapeAppearanceModel.c;
            this.d = shapeAppearanceModel.d;
            this.e = shapeAppearanceModel.e;
            this.f = shapeAppearanceModel.f;
            this.g = shapeAppearanceModel.g;
            this.h = shapeAppearanceModel.h;
            this.i = shapeAppearanceModel.i;
            this.j = shapeAppearanceModel.j;
            this.k = shapeAppearanceModel.k;
            this.l = shapeAppearanceModel.l;
        }

        public static float a(CornerTreatment cornerTreatment) {
            if (cornerTreatment instanceof ym1) {
                return ((ym1) cornerTreatment).a;
            }
            if (cornerTreatment instanceof dv) {
                return ((dv) cornerTreatment).a;
            }
            return -1.0f;
        }

        public ShapeAppearanceModel build() {
            return new ShapeAppearanceModel(this);
        }

        public Builder setAllCornerSizes(CornerSize cornerSize) {
            return setTopLeftCornerSize(cornerSize).setTopRightCornerSize(cornerSize).setBottomRightCornerSize(cornerSize).setBottomLeftCornerSize(cornerSize);
        }

        public Builder setAllCorners(CornerTreatment cornerTreatment) {
            return setTopLeftCorner(cornerTreatment).setTopRightCorner(cornerTreatment).setBottomRightCorner(cornerTreatment).setBottomLeftCorner(cornerTreatment);
        }

        public Builder setAllEdges(EdgeTreatment edgeTreatment) {
            return setLeftEdge(edgeTreatment).setTopEdge(edgeTreatment).setRightEdge(edgeTreatment).setBottomEdge(edgeTreatment);
        }

        public Builder setBottomEdge(EdgeTreatment edgeTreatment) {
            this.k = edgeTreatment;
            return this;
        }

        public Builder setBottomLeftCorner(CornerTreatment cornerTreatment) {
            this.d = cornerTreatment;
            float fA = a(cornerTreatment);
            if (fA != -1.0f) {
                setBottomLeftCornerSize(fA);
            }
            return this;
        }

        public Builder setBottomLeftCornerSize(float f) {
            this.h = new g(f);
            return this;
        }

        public Builder setBottomRightCorner(CornerTreatment cornerTreatment) {
            this.c = cornerTreatment;
            float fA = a(cornerTreatment);
            if (fA != -1.0f) {
                setBottomRightCornerSize(fA);
            }
            return this;
        }

        public Builder setBottomRightCornerSize(float f) {
            this.g = new g(f);
            return this;
        }

        public Builder setLeftEdge(EdgeTreatment edgeTreatment) {
            this.l = edgeTreatment;
            return this;
        }

        public Builder setRightEdge(EdgeTreatment edgeTreatment) {
            this.j = edgeTreatment;
            return this;
        }

        public Builder setTopEdge(EdgeTreatment edgeTreatment) {
            this.i = edgeTreatment;
            return this;
        }

        public Builder setTopLeftCorner(CornerTreatment cornerTreatment) {
            this.a = cornerTreatment;
            float fA = a(cornerTreatment);
            if (fA != -1.0f) {
                setTopLeftCornerSize(fA);
            }
            return this;
        }

        public Builder setTopLeftCornerSize(float f) {
            this.e = new g(f);
            return this;
        }

        public Builder setTopRightCorner(CornerTreatment cornerTreatment) {
            this.b = cornerTreatment;
            float fA = a(cornerTreatment);
            if (fA != -1.0f) {
                setTopRightCornerSize(fA);
            }
            return this;
        }

        public Builder setTopRightCornerSize(float f) {
            this.f = new g(f);
            return this;
        }

        public Builder setBottomLeftCornerSize(CornerSize cornerSize) {
            this.h = cornerSize;
            return this;
        }

        public Builder setBottomRightCornerSize(CornerSize cornerSize) {
            this.g = cornerSize;
            return this;
        }

        public Builder setTopLeftCornerSize(CornerSize cornerSize) {
            this.e = cornerSize;
            return this;
        }

        public Builder setTopRightCornerSize(CornerSize cornerSize) {
            this.f = cornerSize;
            return this;
        }

        public Builder setBottomLeftCorner(int i, CornerSize cornerSize) {
            return setBottomLeftCorner(e03.l(i)).setBottomLeftCornerSize(cornerSize);
        }

        public Builder setBottomRightCorner(int i, CornerSize cornerSize) {
            return setBottomRightCorner(e03.l(i)).setBottomRightCornerSize(cornerSize);
        }

        public Builder setTopLeftCorner(int i, CornerSize cornerSize) {
            return setTopLeftCorner(e03.l(i)).setTopLeftCornerSize(cornerSize);
        }

        public Builder setTopRightCorner(int i, CornerSize cornerSize) {
            return setTopRightCorner(e03.l(i)).setTopRightCornerSize(cornerSize);
        }

        public Builder setAllCornerSizes(float f) {
            return setTopLeftCornerSize(f).setTopRightCornerSize(f).setBottomRightCornerSize(f).setBottomLeftCornerSize(f);
        }

        public Builder setAllCorners(int i, float f) {
            return setAllCorners(e03.l(i)).setAllCornerSizes(f);
        }

        public Builder setBottomLeftCorner(int i, float f) {
            return setBottomLeftCorner(e03.l(i)).setBottomLeftCornerSize(f);
        }

        public Builder setBottomRightCorner(int i, float f) {
            return setBottomRightCorner(e03.l(i)).setBottomRightCornerSize(f);
        }

        public Builder setTopLeftCorner(int i, float f) {
            return setTopLeftCorner(e03.l(i)).setTopLeftCornerSize(f);
        }

        public Builder setTopRightCorner(int i, float f) {
            return setTopRightCorner(e03.l(i)).setTopRightCornerSize(f);
        }

        public Builder() {
            this.a = new ym1();
            this.b = new ym1();
            this.c = new ym1();
            this.d = new ym1();
            this.e = new g(qf.HUE_RED);
            this.f = new g(qf.HUE_RED);
            this.g = new g(qf.HUE_RED);
            this.h = new g(qf.HUE_RED);
            this.i = new EdgeTreatment();
            this.j = new EdgeTreatment();
            this.k = new EdgeTreatment();
            this.l = new EdgeTreatment();
        }
    }

    public ShapeAppearanceModel withCornerSize(CornerSize cornerSize) {
        return toBuilder().setAllCornerSizes(cornerSize).build();
    }

    private ShapeAppearanceModel(Builder builder) {
        this.a = builder.a;
        this.b = builder.b;
        this.c = builder.c;
        this.d = builder.d;
        this.e = builder.e;
        this.f = builder.f;
        this.g = builder.g;
        this.h = builder.h;
        this.i = builder.i;
        this.j = builder.j;
        this.k = builder.k;
        this.l = builder.l;
    }

    public static Builder builder(Context context, AttributeSet attributeSet, int i, int i2) {
        return builder(context, attributeSet, i, i2, 0);
    }

    public static Builder builder(Context context, AttributeSet attributeSet, int i, int i2, int i3) {
        return builder(context, attributeSet, i, i2, new g(i3));
    }

    public static Builder builder(Context context, AttributeSet attributeSet, int i, int i2, CornerSize cornerSize) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, di1.MaterialShape, i, i2);
        int resourceId = typedArrayObtainStyledAttributes.getResourceId(di1.MaterialShape_shapeAppearance, 0);
        int resourceId2 = typedArrayObtainStyledAttributes.getResourceId(di1.MaterialShape_shapeAppearanceOverlay, 0);
        typedArrayObtainStyledAttributes.recycle();
        return builder(context, resourceId, resourceId2, cornerSize);
    }

    public static Builder builder(Context context, int i, int i2) {
        return builder(context, i, i2, 0);
    }

    private static Builder builder(Context context, int i, int i2, int i3) {
        return builder(context, i, i2, new g(i3));
    }

    public static Builder builder() {
        return new Builder();
    }
}
