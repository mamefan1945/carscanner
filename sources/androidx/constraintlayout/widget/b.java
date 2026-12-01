package androidx.constraintlayout.widget;

import android.view.View;
import android.view.ViewGroup;
import androidx.constraintlayout.core.Metrics;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.ConstraintWidgetContainer;
import androidx.constraintlayout.core.widgets.Optimizer;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import defpackage.gr;
import defpackage.qf;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements BasicMeasure.Measurer {
    public final ConstraintLayout a;
    public int b;
    public int c;
    public int d;
    public int e;
    public int f;
    public int g;
    public final /* synthetic */ ConstraintLayout h;

    public b(ConstraintLayout constraintLayout, ConstraintLayout constraintLayout2) {
        this.h = constraintLayout;
        this.a = constraintLayout2;
    }

    public static boolean c(int i, int i2, int i3) {
        if (i == i2) {
            return true;
        }
        int mode = View.MeasureSpec.getMode(i);
        int mode2 = View.MeasureSpec.getMode(i2);
        int size = View.MeasureSpec.getSize(i2);
        if (mode2 == 1073741824) {
            return (mode == Integer.MIN_VALUE || mode == 0) && i3 == size;
        }
        return false;
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.BasicMeasure.Measurer
    public final void a() {
        ConstraintLayout constraintLayout = this.a;
        ArrayList arrayList = constraintLayout.b;
        int childCount = constraintLayout.getChildCount();
        for (int i = 0; i < childCount; i++) {
            View childAt = constraintLayout.getChildAt(i);
            if (childAt instanceof Placeholder) {
                ((Placeholder) childAt).updatePostMeasure(constraintLayout);
            }
        }
        int size = arrayList.size();
        if (size > 0) {
            for (int i2 = 0; i2 < size; i2++) {
                ((ConstraintHelper) arrayList.get(i2)).updatePostMeasure(constraintLayout);
            }
        }
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.BasicMeasure.Measurer
    public final void b(ConstraintWidget constraintWidget, BasicMeasure.Measure measure) {
        long jNanoTime;
        int iMakeMeasureSpec;
        int iMakeMeasureSpec2;
        int baseline;
        int iMax;
        int iMax2;
        int i;
        int iMakeMeasureSpec3;
        int i2;
        if (constraintWidget == null) {
            return;
        }
        if (constraintWidget.getVisibility() == 8 && !constraintWidget.isInPlaceholder()) {
            measure.measuredWidth = 0;
            measure.measuredHeight = 0;
            measure.measuredBaseline = 0;
            return;
        }
        if (constraintWidget.getParent() == null) {
            return;
        }
        ConstraintLayout constraintLayout = this.h;
        Metrics metrics = constraintLayout.n;
        if (metrics != null) {
            metrics.mNumberOfMeasures++;
            jNanoTime = System.nanoTime();
        } else {
            jNanoTime = 0;
        }
        ConstraintWidget.DimensionBehaviour dimensionBehaviour = measure.horizontalBehavior;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = measure.verticalBehavior;
        int i3 = measure.horizontalDimension;
        int i4 = measure.verticalDimension;
        int i5 = this.b + this.c;
        int i6 = this.d;
        View view = (View) constraintWidget.getCompanionWidget();
        int[] iArr = gr.a;
        int i7 = iArr[dimensionBehaviour.ordinal()];
        if (i7 == 1) {
            iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(i3, BasicMeasure.EXACTLY);
        } else if (i7 == 2) {
            iMakeMeasureSpec = ViewGroup.getChildMeasureSpec(this.f, i6, -2);
        } else if (i7 == 3) {
            iMakeMeasureSpec = ViewGroup.getChildMeasureSpec(this.f, constraintWidget.getHorizontalMargin() + i6, -1);
        } else if (i7 != 4) {
            iMakeMeasureSpec = 0;
        } else {
            int childMeasureSpec = ViewGroup.getChildMeasureSpec(this.f, i6, -2);
            boolean z = constraintWidget.mMatchConstraintDefaultWidth == 1;
            int i8 = measure.measureStrategy;
            if (i8 == BasicMeasure.Measure.TRY_GIVEN_DIMENSIONS || i8 == BasicMeasure.Measure.USE_GIVEN_DIMENSIONS) {
                boolean z2 = view.getMeasuredHeight() == constraintWidget.getHeight();
                if (measure.measureStrategy == BasicMeasure.Measure.USE_GIVEN_DIMENSIONS || !z || ((z && z2) || (view instanceof Placeholder) || constraintWidget.isResolvedHorizontally())) {
                    iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(constraintWidget.getWidth(), BasicMeasure.EXACTLY);
                }
            }
            iMakeMeasureSpec = childMeasureSpec;
        }
        int i9 = iArr[dimensionBehaviour2.ordinal()];
        if (i9 == 1) {
            iMakeMeasureSpec2 = View.MeasureSpec.makeMeasureSpec(i4, BasicMeasure.EXACTLY);
        } else if (i9 == 2) {
            iMakeMeasureSpec2 = ViewGroup.getChildMeasureSpec(this.g, i5, -2);
        } else if (i9 == 3) {
            iMakeMeasureSpec2 = ViewGroup.getChildMeasureSpec(this.g, constraintWidget.getVerticalMargin() + i5, -1);
        } else if (i9 != 4) {
            iMakeMeasureSpec2 = 0;
        } else {
            iMakeMeasureSpec2 = ViewGroup.getChildMeasureSpec(this.g, i5, -2);
            boolean z3 = constraintWidget.mMatchConstraintDefaultHeight == 1;
            int i10 = measure.measureStrategy;
            if (i10 == BasicMeasure.Measure.TRY_GIVEN_DIMENSIONS || i10 == BasicMeasure.Measure.USE_GIVEN_DIMENSIONS) {
                boolean z4 = view.getMeasuredWidth() == constraintWidget.getWidth();
                if (measure.measureStrategy == BasicMeasure.Measure.USE_GIVEN_DIMENSIONS || !z3 || ((z3 && z4) || (view instanceof Placeholder) || constraintWidget.isResolvedVertically())) {
                    iMakeMeasureSpec2 = View.MeasureSpec.makeMeasureSpec(constraintWidget.getHeight(), BasicMeasure.EXACTLY);
                }
            }
        }
        ConstraintWidgetContainer constraintWidgetContainer = (ConstraintWidgetContainer) constraintWidget.getParent();
        if (constraintWidgetContainer != null && Optimizer.enabled(constraintLayout.g, 256) && view.getMeasuredWidth() == constraintWidget.getWidth() && view.getMeasuredWidth() < constraintWidgetContainer.getWidth() && view.getMeasuredHeight() == constraintWidget.getHeight() && view.getMeasuredHeight() < constraintWidgetContainer.getHeight() && view.getBaseline() == constraintWidget.getBaselineDistance() && !constraintWidget.isMeasureRequested() && c(constraintWidget.getLastHorizontalMeasureSpec(), iMakeMeasureSpec, constraintWidget.getWidth()) && c(constraintWidget.getLastVerticalMeasureSpec(), iMakeMeasureSpec2, constraintWidget.getHeight())) {
            measure.measuredWidth = constraintWidget.getWidth();
            measure.measuredHeight = constraintWidget.getHeight();
            measure.measuredBaseline = constraintWidget.getBaselineDistance();
            return;
        }
        ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
        boolean z5 = dimensionBehaviour == dimensionBehaviour3;
        boolean z6 = dimensionBehaviour2 == dimensionBehaviour3;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour4 = ConstraintWidget.DimensionBehaviour.MATCH_PARENT;
        boolean z7 = dimensionBehaviour2 == dimensionBehaviour4 || dimensionBehaviour2 == ConstraintWidget.DimensionBehaviour.FIXED;
        boolean z8 = dimensionBehaviour == dimensionBehaviour4 || dimensionBehaviour == ConstraintWidget.DimensionBehaviour.FIXED;
        boolean z9 = z5 && constraintWidget.mDimensionRatio > qf.HUE_RED;
        boolean z10 = z6 && constraintWidget.mDimensionRatio > qf.HUE_RED;
        if (view == null) {
            return;
        }
        ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) view.getLayoutParams();
        int i11 = measure.measureStrategy;
        boolean z11 = z8;
        if (i11 != BasicMeasure.Measure.TRY_GIVEN_DIMENSIONS && i11 != BasicMeasure.Measure.USE_GIVEN_DIMENSIONS && z5 && constraintWidget.mMatchConstraintDefaultWidth == 0 && z6 && constraintWidget.mMatchConstraintDefaultHeight == 0) {
            iMax2 = 0;
            i2 = -1;
            baseline = 0;
            iMax = 0;
        } else {
            if ((view instanceof VirtualLayout) && (constraintWidget instanceof androidx.constraintlayout.core.widgets.VirtualLayout)) {
                ((VirtualLayout) view).onMeasure((androidx.constraintlayout.core.widgets.VirtualLayout) constraintWidget, iMakeMeasureSpec, iMakeMeasureSpec2);
            } else {
                view.measure(iMakeMeasureSpec, iMakeMeasureSpec2);
            }
            constraintWidget.setLastMeasureSpec(iMakeMeasureSpec, iMakeMeasureSpec2);
            int measuredWidth = view.getMeasuredWidth();
            int measuredHeight = view.getMeasuredHeight();
            baseline = view.getBaseline();
            int i12 = constraintWidget.mMatchConstraintMinWidth;
            iMax = i12 > 0 ? Math.max(i12, measuredWidth) : measuredWidth;
            int i13 = iMakeMeasureSpec2;
            int i14 = constraintWidget.mMatchConstraintMaxWidth;
            if (i14 > 0) {
                iMax = Math.min(i14, iMax);
            }
            int i15 = constraintWidget.mMatchConstraintMinHeight;
            iMax2 = i15 > 0 ? Math.max(i15, measuredHeight) : measuredHeight;
            int i16 = iMakeMeasureSpec;
            int i17 = constraintWidget.mMatchConstraintMaxHeight;
            if (i17 > 0) {
                iMax2 = Math.min(i17, iMax2);
            }
            if (!Optimizer.enabled(constraintLayout.g, 1)) {
                if (z9 && z7) {
                    iMax = (int) ((iMax2 * constraintWidget.mDimensionRatio) + 0.5f);
                } else if (z10 && z11) {
                    iMax2 = (int) ((iMax / constraintWidget.mDimensionRatio) + 0.5f);
                }
            }
            if (measuredWidth != iMax || measuredHeight != iMax2) {
                if (measuredWidth != iMax) {
                    i = BasicMeasure.EXACTLY;
                    iMakeMeasureSpec3 = View.MeasureSpec.makeMeasureSpec(iMax, BasicMeasure.EXACTLY);
                } else {
                    i = BasicMeasure.EXACTLY;
                    iMakeMeasureSpec3 = i16;
                }
                int iMakeMeasureSpec4 = measuredHeight != iMax2 ? View.MeasureSpec.makeMeasureSpec(iMax2, i) : i13;
                view.measure(iMakeMeasureSpec3, iMakeMeasureSpec4);
                constraintWidget.setLastMeasureSpec(iMakeMeasureSpec3, iMakeMeasureSpec4);
                iMax = view.getMeasuredWidth();
                iMax2 = view.getMeasuredHeight();
                baseline = view.getBaseline();
            }
            i2 = -1;
        }
        boolean z12 = baseline != i2;
        measure.measuredNeedsSolverPass = (iMax == measure.horizontalDimension && iMax2 == measure.verticalDimension) ? false : true;
        if (layoutParams.c) {
            z12 = true;
        }
        if (z12 && baseline != -1 && constraintWidget.getBaselineDistance() != baseline) {
            measure.measuredNeedsSolverPass = true;
        }
        measure.measuredWidth = iMax;
        measure.measuredHeight = iMax2;
        measure.measuredHasBaseline = z12;
        measure.measuredBaseline = baseline;
        if (constraintLayout.n != null) {
            long jNanoTime2 = System.nanoTime();
            Metrics metrics2 = constraintLayout.n;
            metrics2.measuresWidgetsDuration = (jNanoTime2 - jNanoTime) + metrics2.measuresWidgetsDuration;
        }
    }
}
