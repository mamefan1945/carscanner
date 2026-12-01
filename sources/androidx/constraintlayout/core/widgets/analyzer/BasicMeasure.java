package androidx.constraintlayout.core.widgets.analyzer;

import androidx.constraintlayout.core.LinearSystem;
import androidx.constraintlayout.core.Metrics;
import androidx.constraintlayout.core.widgets.Barrier;
import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.ConstraintWidgetContainer;
import androidx.constraintlayout.core.widgets.Guideline;
import androidx.constraintlayout.core.widgets.Helper;
import androidx.constraintlayout.core.widgets.Optimizer;
import androidx.constraintlayout.core.widgets.VirtualLayout;
import defpackage.qf;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BasicMeasure {
    public static final int AT_MOST = Integer.MIN_VALUE;
    public static final int EXACTLY = 1073741824;
    public static final int FIXED = -3;
    public static final int MATCH_PARENT = -1;
    public static final int UNSPECIFIED = 0;
    public static final int WRAP_CONTENT = -2;
    public final ArrayList a = new ArrayList();
    public final Measure b = new Measure();
    public final ConstraintWidgetContainer c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Measure {
        public static int SELF_DIMENSIONS = 0;
        public static int TRY_GIVEN_DIMENSIONS = 1;
        public static int USE_GIVEN_DIMENSIONS = 2;
        public ConstraintWidget.DimensionBehaviour horizontalBehavior;
        public int horizontalDimension;
        public int measureStrategy;
        public int measuredBaseline;
        public boolean measuredHasBaseline;
        public int measuredHeight;
        public boolean measuredNeedsSolverPass;
        public int measuredWidth;
        public ConstraintWidget.DimensionBehaviour verticalBehavior;
        public int verticalDimension;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Measurer {
        void a();

        void b(ConstraintWidget constraintWidget, Measure measure);
    }

    public BasicMeasure(ConstraintWidgetContainer constraintWidgetContainer) {
        this.c = constraintWidgetContainer;
    }

    public final boolean a(int i, ConstraintWidget constraintWidget, Measurer measurer) {
        ConstraintWidget.DimensionBehaviour horizontalDimensionBehaviour = constraintWidget.getHorizontalDimensionBehaviour();
        Measure measure = this.b;
        measure.horizontalBehavior = horizontalDimensionBehaviour;
        measure.verticalBehavior = constraintWidget.getVerticalDimensionBehaviour();
        measure.horizontalDimension = constraintWidget.getWidth();
        measure.verticalDimension = constraintWidget.getHeight();
        measure.measuredNeedsSolverPass = false;
        measure.measureStrategy = i;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour = measure.horizontalBehavior;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
        boolean z = dimensionBehaviour == dimensionBehaviour2;
        boolean z2 = measure.verticalBehavior == dimensionBehaviour2;
        boolean z3 = z && constraintWidget.mDimensionRatio > qf.HUE_RED;
        boolean z4 = z2 && constraintWidget.mDimensionRatio > qf.HUE_RED;
        if (z3 && constraintWidget.mResolvedMatchConstraintDefault[0] == 4) {
            measure.horizontalBehavior = ConstraintWidget.DimensionBehaviour.FIXED;
        }
        if (z4 && constraintWidget.mResolvedMatchConstraintDefault[1] == 4) {
            measure.verticalBehavior = ConstraintWidget.DimensionBehaviour.FIXED;
        }
        measurer.b(constraintWidget, measure);
        constraintWidget.setWidth(measure.measuredWidth);
        constraintWidget.setHeight(measure.measuredHeight);
        constraintWidget.setHasBaseline(measure.measuredHasBaseline);
        constraintWidget.setBaselineDistance(measure.measuredBaseline);
        measure.measureStrategy = Measure.SELF_DIMENSIONS;
        return measure.measuredNeedsSolverPass;
    }

    public final void b(ConstraintWidgetContainer constraintWidgetContainer, int i, int i2, int i3) {
        long jNanoTime = constraintWidgetContainer.mMetrics != null ? System.nanoTime() : 0L;
        int minWidth = constraintWidgetContainer.getMinWidth();
        int minHeight = constraintWidgetContainer.getMinHeight();
        constraintWidgetContainer.setMinWidth(0);
        constraintWidgetContainer.setMinHeight(0);
        constraintWidgetContainer.setWidth(i2);
        constraintWidgetContainer.setHeight(i3);
        constraintWidgetContainer.setMinWidth(minWidth);
        constraintWidgetContainer.setMinHeight(minHeight);
        ConstraintWidgetContainer constraintWidgetContainer2 = this.c;
        constraintWidgetContainer2.setPass(i);
        constraintWidgetContainer2.layout();
        if (constraintWidgetContainer.mMetrics != null) {
            long jNanoTime2 = System.nanoTime();
            Metrics metrics = constraintWidgetContainer.mMetrics;
            metrics.mSolverPasses++;
            metrics.measuresLayoutDuration = (jNanoTime2 - jNanoTime) + metrics.measuresLayoutDuration;
        }
    }

    /* JADX WARN: Code duplicated, block: B:148:0x01c8  */
    /* JADX WARN: Code duplicated, block: B:150:0x01d1  */
    /* JADX WARN: Code duplicated, block: B:268:0x01d7 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:269:0x01d7 A[SYNTHETIC] */
    public long solverMeasure(ConstraintWidgetContainer constraintWidgetContainer, int i, int i2, int i3, int i4, int i5, int i6, int i7, int i8, int i9) {
        float f;
        long j;
        boolean zDirectMeasureWithOrientation;
        int i10;
        boolean z;
        int i11;
        long j2;
        int i12;
        long j3;
        ArrayList arrayList;
        int i13;
        int i14;
        int i15;
        boolean z2;
        boolean z3;
        boolean z4;
        boolean z5;
        int i16;
        int i17;
        boolean z6;
        Metrics metrics;
        HorizontalWidgetRun horizontalWidgetRun;
        VerticalWidgetRun verticalWidgetRun;
        boolean zDirectMeasureWithOrientation2;
        Metrics metrics2;
        Measurer measurer = constraintWidgetContainer.getMeasurer();
        int size = constraintWidgetContainer.mChildren.size();
        int width = constraintWidgetContainer.getWidth();
        int height = constraintWidgetContainer.getHeight();
        boolean zEnabled = Optimizer.enabled(i, 128);
        int i18 = 0;
        boolean z7 = zEnabled || Optimizer.enabled(i, 64);
        if (z7) {
            int i19 = 0;
            while (true) {
                if (i19 < size) {
                    ConstraintWidget constraintWidget = constraintWidgetContainer.mChildren.get(i19);
                    f = qf.HUE_RED;
                    ConstraintWidget.DimensionBehaviour horizontalDimensionBehaviour = constraintWidget.getHorizontalDimensionBehaviour();
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                    boolean z8 = (horizontalDimensionBehaviour == dimensionBehaviour) && (constraintWidget.getVerticalDimensionBehaviour() == dimensionBehaviour) && constraintWidget.getDimensionRatio() > qf.HUE_RED;
                    if ((constraintWidget.isInHorizontalChain() && z8) || ((constraintWidget.isInVerticalChain() && z8) || (constraintWidget instanceof VirtualLayout) || constraintWidget.isInHorizontalChain() || constraintWidget.isInVerticalChain())) {
                        z7 = false;
                    } else {
                        i19++;
                    }
                } else {
                    f = qf.HUE_RED;
                }
            }
        } else {
            f = qf.HUE_RED;
        }
        if (z7 && (metrics2 = LinearSystem.sMetrics) != null) {
            metrics2.measures++;
        }
        boolean z9 = z7 & ((i4 == 1073741824 && i6 == 1073741824) || zEnabled);
        if (z9) {
            j = 1;
            int iMin = Math.min(constraintWidgetContainer.getMaxWidth(), i5);
            int iMin2 = Math.min(constraintWidgetContainer.getMaxHeight(), i7);
            if (i4 == 1073741824 && constraintWidgetContainer.getWidth() != iMin) {
                constraintWidgetContainer.setWidth(iMin);
                constraintWidgetContainer.invalidateGraph();
            }
            if (i6 == 1073741824 && constraintWidgetContainer.getHeight() != iMin2) {
                constraintWidgetContainer.setHeight(iMin2);
                constraintWidgetContainer.invalidateGraph();
            }
            if (i4 == 1073741824 && i6 == 1073741824) {
                zDirectMeasureWithOrientation = constraintWidgetContainer.directMeasure(zEnabled);
                i10 = 2;
            } else {
                boolean zDirectMeasureSetup = constraintWidgetContainer.directMeasureSetup(zEnabled);
                if (i4 == 1073741824) {
                    zDirectMeasureWithOrientation2 = zDirectMeasureSetup & constraintWidgetContainer.directMeasureWithOrientation(zEnabled, 0);
                    i10 = 1;
                } else {
                    zDirectMeasureWithOrientation2 = zDirectMeasureSetup;
                    i10 = 0;
                }
                if (i6 == 1073741824) {
                    zDirectMeasureWithOrientation = constraintWidgetContainer.directMeasureWithOrientation(zEnabled, 1) & zDirectMeasureWithOrientation2;
                    i10++;
                } else {
                    zDirectMeasureWithOrientation = zDirectMeasureWithOrientation2;
                }
            }
            if (zDirectMeasureWithOrientation) {
                constraintWidgetContainer.updateFromRuns(i4 == 1073741824, i6 == 1073741824);
            }
        } else {
            j = 1;
            zDirectMeasureWithOrientation = false;
            i10 = 0;
        }
        if (zDirectMeasureWithOrientation && i10 == 2) {
            j3 = 0;
        } else {
            int optimizationLevel = constraintWidgetContainer.getOptimizationLevel();
            if (size > 0) {
                int size2 = constraintWidgetContainer.mChildren.size();
                boolean zOptimizeFor = constraintWidgetContainer.optimizeFor(64);
                Measurer measurer2 = constraintWidgetContainer.getMeasurer();
                int i20 = 0;
                while (i20 < size2) {
                    ConstraintWidget constraintWidget2 = constraintWidgetContainer.mChildren.get(i20);
                    if ((constraintWidget2 instanceof Guideline) || (constraintWidget2 instanceof Barrier) || constraintWidget2.isInVirtualLayout() || (zOptimizeFor && (horizontalWidgetRun = constraintWidget2.mHorizontalRun) != null && (verticalWidgetRun = constraintWidget2.mVerticalRun) != null && horizontalWidgetRun.c.resolved && verticalWidgetRun.c.resolved)) {
                        z5 = z9;
                        i16 = size;
                    } else {
                        ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = constraintWidget2.getDimensionBehaviour(i18);
                        ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = constraintWidget2.getDimensionBehaviour(1);
                        ConstraintWidget.DimensionBehaviour dimensionBehaviour4 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                        z5 = z9;
                        if (dimensionBehaviour2 == dimensionBehaviour4) {
                            i16 = size;
                            i17 = 1;
                            if (constraintWidget2.mMatchConstraintDefaultWidth != 1 && dimensionBehaviour3 == dimensionBehaviour4 && constraintWidget2.mMatchConstraintDefaultHeight != 1) {
                                z6 = true;
                            }
                            if (!z6 && constraintWidgetContainer.optimizeFor(i17) && !(constraintWidget2 instanceof VirtualLayout)) {
                                if (dimensionBehaviour2 == dimensionBehaviour4 && constraintWidget2.mMatchConstraintDefaultWidth == 0 && dimensionBehaviour3 != dimensionBehaviour4 && !constraintWidget2.isInHorizontalChain()) {
                                    z6 = true;
                                }
                                if (dimensionBehaviour3 == dimensionBehaviour4 && constraintWidget2.mMatchConstraintDefaultHeight == 0 && dimensionBehaviour2 != dimensionBehaviour4 && !constraintWidget2.isInHorizontalChain()) {
                                    z6 = true;
                                }
                                if ((dimensionBehaviour2 != dimensionBehaviour4 || dimensionBehaviour3 == dimensionBehaviour4) && constraintWidget2.mDimensionRatio > f) {
                                }
                            }
                            if (z6) {
                                a(Measure.SELF_DIMENSIONS, constraintWidget2, measurer2);
                                metrics = constraintWidgetContainer.mMetrics;
                                if (metrics != null) {
                                    metrics.measuredWidgets += j;
                                }
                            }
                        } else {
                            i16 = size;
                            i17 = 1;
                        }
                        z6 = false;
                        if (!z6) {
                            if (dimensionBehaviour2 == dimensionBehaviour4) {
                                z6 = true;
                            }
                            if (dimensionBehaviour3 == dimensionBehaviour4) {
                                z6 = true;
                            }
                            z6 = dimensionBehaviour2 != dimensionBehaviour4 ? true : true;
                        }
                        if (z6) {
                            a(Measure.SELF_DIMENSIONS, constraintWidget2, measurer2);
                            metrics = constraintWidgetContainer.mMetrics;
                            if (metrics != null) {
                                metrics.measuredWidgets += j;
                            }
                        }
                    }
                    i20++;
                    z9 = z5;
                    size = i16;
                    i18 = 0;
                }
                z = z9;
                i11 = size;
                measurer2.a();
            } else {
                z = z9;
                i11 = size;
            }
            long jNanoTime = constraintWidgetContainer.mMetrics != null ? System.nanoTime() : 0L;
            updateHierarchy(constraintWidgetContainer);
            ArrayList arrayList2 = this.a;
            int size3 = arrayList2.size();
            if (i11 > 0) {
                b(constraintWidgetContainer, 0, width, height);
            }
            if (size3 > 0) {
                ConstraintWidget.DimensionBehaviour horizontalDimensionBehaviour2 = constraintWidgetContainer.getHorizontalDimensionBehaviour();
                ConstraintWidget.DimensionBehaviour dimensionBehaviour5 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                boolean z10 = horizontalDimensionBehaviour2 == dimensionBehaviour5;
                boolean z11 = constraintWidgetContainer.getVerticalDimensionBehaviour() == dimensionBehaviour5;
                int width2 = constraintWidgetContainer.getWidth();
                ConstraintWidgetContainer constraintWidgetContainer2 = this.c;
                int iMax = Math.max(width2, constraintWidgetContainer2.getMinWidth());
                int iMax2 = Math.max(constraintWidgetContainer.getHeight(), constraintWidgetContainer2.getMinHeight());
                int i21 = 0;
                boolean zNeedSolverPass = false;
                while (i21 < size3) {
                    ConstraintWidget constraintWidget3 = (ConstraintWidget) arrayList2.get(i21);
                    long j4 = jNanoTime;
                    if (constraintWidget3 instanceof VirtualLayout) {
                        int width3 = constraintWidget3.getWidth();
                        int height2 = constraintWidget3.getHeight();
                        z2 = z11;
                        boolean zA = zNeedSolverPass | a(Measure.TRY_GIVEN_DIMENSIONS, constraintWidget3, measurer);
                        Metrics metrics3 = constraintWidgetContainer.mMetrics;
                        z3 = z10;
                        if (metrics3 != null) {
                            metrics3.measuredMatchWidgets += j;
                        }
                        int width4 = constraintWidget3.getWidth();
                        int height3 = constraintWidget3.getHeight();
                        if (width4 != width3) {
                            constraintWidget3.setWidth(width4);
                            if (z3 && constraintWidget3.getRight() > iMax) {
                                iMax = Math.max(iMax, constraintWidget3.getAnchor(ConstraintAnchor.Type.RIGHT).getMargin() + constraintWidget3.getRight());
                            }
                            z4 = true;
                        } else {
                            z4 = zA;
                        }
                        if (height3 != height2) {
                            constraintWidget3.setHeight(height3);
                            if (z2 && constraintWidget3.getBottom() > iMax2) {
                                iMax2 = Math.max(iMax2, constraintWidget3.getAnchor(ConstraintAnchor.Type.BOTTOM).getMargin() + constraintWidget3.getBottom());
                            }
                            z4 = true;
                        }
                        zNeedSolverPass = z4 | ((VirtualLayout) constraintWidget3).needSolverPass();
                    } else {
                        z2 = z11;
                        z3 = z10;
                    }
                    i21++;
                    z11 = z2;
                    jNanoTime = j4;
                    z10 = z3;
                }
                j2 = jNanoTime;
                boolean z12 = z11;
                boolean z13 = z10;
                int i22 = 0;
                while (true) {
                    if (i22 < 2) {
                        boolean zA2 = zNeedSolverPass;
                        int i23 = 0;
                        while (i23 < size3) {
                            ConstraintWidget constraintWidget4 = (ConstraintWidget) arrayList2.get(i23);
                            if (((constraintWidget4 instanceof Helper) && !(constraintWidget4 instanceof VirtualLayout)) || (constraintWidget4 instanceof Guideline) || constraintWidget4.getVisibility() == 8 || ((z && constraintWidget4.mHorizontalRun.c.resolved && constraintWidget4.mVerticalRun.c.resolved) || (constraintWidget4 instanceof VirtualLayout))) {
                                arrayList = arrayList2;
                                i13 = size3;
                                i14 = optimizationLevel;
                                i15 = i23;
                            } else {
                                int width5 = constraintWidget4.getWidth();
                                int height4 = constraintWidget4.getHeight();
                                arrayList = arrayList2;
                                int baselineDistance = constraintWidget4.getBaselineDistance();
                                int i24 = Measure.TRY_GIVEN_DIMENSIONS;
                                i13 = size3;
                                if (i22 == 1) {
                                    i24 = Measure.USE_GIVEN_DIMENSIONS;
                                }
                                zA2 |= a(i24, constraintWidget4, measurer);
                                Metrics metrics4 = constraintWidgetContainer.mMetrics;
                                i14 = optimizationLevel;
                                i15 = i23;
                                if (metrics4 != null) {
                                    metrics4.measuredMatchWidgets += j;
                                }
                                int width6 = constraintWidget4.getWidth();
                                int height5 = constraintWidget4.getHeight();
                                if (width6 != width5) {
                                    constraintWidget4.setWidth(width6);
                                    if (z13 && constraintWidget4.getRight() > iMax) {
                                        iMax = Math.max(iMax, constraintWidget4.getAnchor(ConstraintAnchor.Type.RIGHT).getMargin() + constraintWidget4.getRight());
                                    }
                                    zA2 = true;
                                }
                                if (height5 != height4) {
                                    constraintWidget4.setHeight(height5);
                                    if (z12 && constraintWidget4.getBottom() > iMax2) {
                                        iMax2 = Math.max(iMax2, constraintWidget4.getAnchor(ConstraintAnchor.Type.BOTTOM).getMargin() + constraintWidget4.getBottom());
                                    }
                                    zA2 = true;
                                }
                                if (constraintWidget4.hasBaseline() && baselineDistance != constraintWidget4.getBaselineDistance()) {
                                    zA2 = true;
                                }
                            }
                            i23 = i15 + 1;
                            size3 = i13;
                            arrayList2 = arrayList;
                            optimizationLevel = i14;
                        }
                        ArrayList arrayList3 = arrayList2;
                        int i25 = size3;
                        int i26 = optimizationLevel;
                        if (!zA2) {
                            i12 = i26;
                            break;
                        }
                        i22++;
                        b(constraintWidgetContainer, i22, width, height);
                        size3 = i25;
                        arrayList2 = arrayList3;
                        optimizationLevel = i26;
                        zNeedSolverPass = false;
                    }
                }
                constraintWidgetContainer.setOptimizationLevel(i12);
                j3 = j2;
            } else {
                j2 = jNanoTime;
            }
            i12 = optimizationLevel;
            constraintWidgetContainer.setOptimizationLevel(i12);
            j3 = j2;
        }
        return constraintWidgetContainer.mMetrics != null ? System.nanoTime() - j3 : j3;
    }

    public void updateHierarchy(ConstraintWidgetContainer constraintWidgetContainer) {
        ArrayList arrayList = this.a;
        arrayList.clear();
        int size = constraintWidgetContainer.mChildren.size();
        for (int i = 0; i < size; i++) {
            ConstraintWidget constraintWidget = constraintWidgetContainer.mChildren.get(i);
            ConstraintWidget.DimensionBehaviour horizontalDimensionBehaviour = constraintWidget.getHorizontalDimensionBehaviour();
            ConstraintWidget.DimensionBehaviour dimensionBehaviour = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
            if (horizontalDimensionBehaviour == dimensionBehaviour || constraintWidget.getVerticalDimensionBehaviour() == dimensionBehaviour) {
                arrayList.add(constraintWidget);
            }
        }
        constraintWidgetContainer.invalidateGraph();
    }
}
