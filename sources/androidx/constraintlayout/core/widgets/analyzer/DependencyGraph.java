package androidx.constraintlayout.core.widgets.analyzer;

import androidx.constraintlayout.core.widgets.Barrier;
import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.ConstraintWidgetContainer;
import androidx.constraintlayout.core.widgets.Guideline;
import androidx.constraintlayout.core.widgets.HelperWidget;
import defpackage.b2;
import defpackage.cz;
import defpackage.lf;
import defpackage.lh0;
import defpackage.qf;
import defpackage.vn1;
import defpackage.wh0;
import java.util.ArrayList;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DependencyGraph {
    public final ConstraintWidgetContainer a;
    public final ConstraintWidgetContainer d;
    public BasicMeasure.Measurer f;
    public final BasicMeasure.Measure g;
    public final ArrayList h;
    public boolean b = true;
    public boolean c = true;
    public final ArrayList e = new ArrayList();

    public DependencyGraph(ConstraintWidgetContainer constraintWidgetContainer) {
        new ArrayList();
        this.f = null;
        this.g = new BasicMeasure.Measure();
        this.h = new ArrayList();
        this.a = constraintWidgetContainer;
        this.d = constraintWidgetContainer;
    }

    public final void a(DependencyNode dependencyNode, int i, DependencyNode dependencyNode2, ArrayList arrayList, vn1 vn1Var) {
        DependencyGraph dependencyGraph;
        int i2;
        DependencyNode dependencyNode3;
        ArrayList arrayList2;
        WidgetRun widgetRun = dependencyNode.a;
        if (widgetRun.b == null) {
            ConstraintWidgetContainer constraintWidgetContainer = this.a;
            if (widgetRun == constraintWidgetContainer.mHorizontalRun || widgetRun == constraintWidgetContainer.mVerticalRun) {
                return;
            }
            int i3 = 0;
            if (vn1Var == null) {
                vn1Var = new vn1();
                vn1Var.position = 0;
                vn1Var.dual = false;
                vn1Var.a = null;
                vn1Var.b = new ArrayList();
                vn1.index++;
                vn1Var.a = widgetRun;
                arrayList.add(vn1Var);
            }
            vn1 vn1Var2 = vn1Var;
            widgetRun.b = vn1Var2;
            vn1Var2.b.add(widgetRun);
            ArrayList arrayList3 = widgetRun.start.f;
            int size = arrayList3.size();
            int i4 = 0;
            while (i4 < size) {
                int i5 = i4 + 1;
                Dependency dependency = (Dependency) arrayList3.get(i4);
                if (dependency instanceof DependencyNode) {
                    dependencyGraph = this;
                    i2 = i;
                    dependencyNode3 = dependencyNode2;
                    arrayList2 = arrayList;
                    dependencyGraph.a((DependencyNode) dependency, i2, dependencyNode3, arrayList2, vn1Var2);
                } else {
                    dependencyGraph = this;
                    i2 = i;
                    dependencyNode3 = dependencyNode2;
                    arrayList2 = arrayList;
                }
                this = dependencyGraph;
                i = i2;
                dependencyNode2 = dependencyNode3;
                arrayList = arrayList2;
                i4 = i5;
            }
            DependencyGraph dependencyGraph2 = this;
            int i6 = i;
            DependencyNode dependencyNode4 = dependencyNode2;
            ArrayList arrayList4 = arrayList;
            ArrayList arrayList5 = widgetRun.end.f;
            int size2 = arrayList5.size();
            int i7 = 0;
            while (i7 < size2) {
                Object obj = arrayList5.get(i7);
                i7++;
                Dependency dependency2 = (Dependency) obj;
                if (dependency2 instanceof DependencyNode) {
                    dependencyGraph2.a((DependencyNode) dependency2, i6, dependencyNode4, arrayList4, vn1Var2);
                }
            }
            if (i6 == 1 && (widgetRun instanceof VerticalWidgetRun)) {
                ArrayList arrayList6 = ((VerticalWidgetRun) widgetRun).baseline.f;
                int size3 = arrayList6.size();
                int i8 = 0;
                while (i8 < size3) {
                    Object obj2 = arrayList6.get(i8);
                    i8++;
                    Dependency dependency3 = (Dependency) obj2;
                    if (dependency3 instanceof DependencyNode) {
                        dependencyGraph2.a((DependencyNode) dependency3, i6, dependencyNode4, arrayList4, vn1Var2);
                    }
                }
            }
            ArrayList arrayList7 = widgetRun.start.g;
            int size4 = arrayList7.size();
            int i9 = 0;
            while (i9 < size4) {
                Object obj3 = arrayList7.get(i9);
                i9++;
                DependencyNode dependencyNode5 = (DependencyNode) obj3;
                if (dependencyNode5 == dependencyNode4) {
                    vn1Var2.dual = true;
                }
                dependencyGraph2.a(dependencyNode5, i6, dependencyNode4, arrayList4, vn1Var2);
            }
            ArrayList arrayList8 = widgetRun.end.g;
            int size5 = arrayList8.size();
            int i10 = 0;
            while (i10 < size5) {
                Object obj4 = arrayList8.get(i10);
                i10++;
                DependencyNode dependencyNode6 = (DependencyNode) obj4;
                if (dependencyNode6 == dependencyNode4) {
                    vn1Var2.dual = true;
                }
                dependencyGraph2.a(dependencyNode6, i6, dependencyNode4, arrayList4, vn1Var2);
            }
            if (i6 == 1 && (widgetRun instanceof VerticalWidgetRun)) {
                ArrayList arrayList9 = ((VerticalWidgetRun) widgetRun).baseline.g;
                int size6 = arrayList9.size();
                while (i3 < size6) {
                    Object obj5 = arrayList9.get(i3);
                    i3++;
                    dependencyGraph2.a((DependencyNode) obj5, i6, dependencyNode4, arrayList4, vn1Var2);
                }
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:100:0x01ad  */
    /* JADX WARN: Code duplicated, block: B:122:0x027b A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:124:0x027f A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:134:0x02c8  */
    /* JADX WARN: Code duplicated, block: B:71:0x00d3 A[PHI: r3 r13 r17
  0x00d3: PHI (r3v19 androidx.constraintlayout.core.widgets.ConstraintWidget$DimensionBehaviour) = 
  (r3v17 androidx.constraintlayout.core.widgets.ConstraintWidget$DimensionBehaviour)
  (r3v75 androidx.constraintlayout.core.widgets.ConstraintWidget$DimensionBehaviour)
 binds: [B:69:0x00cd, B:62:0x00c0] A[DONT_GENERATE, DONT_INLINE]
  0x00d3: PHI (r13v2 androidx.constraintlayout.core.widgets.ConstraintWidget$DimensionBehaviour) = 
  (r13v1 androidx.constraintlayout.core.widgets.ConstraintWidget$DimensionBehaviour)
  (r13v6 androidx.constraintlayout.core.widgets.ConstraintWidget$DimensionBehaviour)
 binds: [B:69:0x00cd, B:62:0x00c0] A[DONT_GENERATE, DONT_INLINE]
  0x00d3: PHI (r17v2 float) = (r17v1 float), (r17v3 float) binds: [B:69:0x00cd, B:62:0x00c0] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:76:0x00dc  */
    /* JADX WARN: Code duplicated, block: B:97:0x01a7 A[ADDED_TO_REGION] */
    public final void b(ConstraintWidgetContainer constraintWidgetContainer) {
        float f;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour2;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour3;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour4;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour5;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour6;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour7;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour8;
        ArrayList<ConstraintWidget> arrayList = constraintWidgetContainer.mChildren;
        int size = arrayList.size();
        char c = 0;
        int i = 0;
        while (i < size) {
            ConstraintWidget constraintWidget = arrayList.get(i);
            i++;
            ConstraintWidget constraintWidget2 = constraintWidget;
            ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr = constraintWidget2.mListDimensionBehaviors;
            ConstraintWidget.DimensionBehaviour dimensionBehaviour9 = dimensionBehaviourArr[c];
            ConstraintWidget.DimensionBehaviour dimensionBehaviour10 = dimensionBehaviourArr[1];
            if (constraintWidget2.getVisibility() == 8) {
                constraintWidget2.measured = true;
            } else {
                if (constraintWidget2.mMatchConstraintPercentWidth < 1.0f && dimensionBehaviour9 == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                    constraintWidget2.mMatchConstraintDefaultWidth = 2;
                }
                if (constraintWidget2.mMatchConstraintPercentHeight < 1.0f && dimensionBehaviour10 == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                    constraintWidget2.mMatchConstraintDefaultHeight = 2;
                }
                if (constraintWidget2.getDimensionRatio() > qf.HUE_RED) {
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour11 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                    if (dimensionBehaviour9 == dimensionBehaviour11 && (dimensionBehaviour10 == ConstraintWidget.DimensionBehaviour.WRAP_CONTENT || dimensionBehaviour10 == ConstraintWidget.DimensionBehaviour.FIXED)) {
                        constraintWidget2.mMatchConstraintDefaultWidth = 3;
                    } else if (dimensionBehaviour10 == dimensionBehaviour11 && (dimensionBehaviour9 == ConstraintWidget.DimensionBehaviour.WRAP_CONTENT || dimensionBehaviour9 == ConstraintWidget.DimensionBehaviour.FIXED)) {
                        constraintWidget2.mMatchConstraintDefaultHeight = 3;
                    } else if (dimensionBehaviour9 == dimensionBehaviour11 && dimensionBehaviour10 == dimensionBehaviour11) {
                        if (constraintWidget2.mMatchConstraintDefaultWidth == 0) {
                            constraintWidget2.mMatchConstraintDefaultWidth = 3;
                        }
                        if (constraintWidget2.mMatchConstraintDefaultHeight == 0) {
                            constraintWidget2.mMatchConstraintDefaultHeight = 3;
                        }
                    }
                }
                ConstraintWidget.DimensionBehaviour dimensionBehaviour12 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                if (dimensionBehaviour9 == dimensionBehaviour12 && constraintWidget2.mMatchConstraintDefaultWidth == 1 && (constraintWidget2.mLeft.mTarget == null || constraintWidget2.mRight.mTarget == null)) {
                    dimensionBehaviour9 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                }
                if (dimensionBehaviour10 == dimensionBehaviour12 && constraintWidget2.mMatchConstraintDefaultHeight == 1 && (constraintWidget2.mTop.mTarget == null || constraintWidget2.mBottom.mTarget == null)) {
                    dimensionBehaviour10 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                }
                HorizontalWidgetRun horizontalWidgetRun = constraintWidget2.mHorizontalRun;
                horizontalWidgetRun.mDimensionBehavior = dimensionBehaviour9;
                int i2 = constraintWidget2.mMatchConstraintDefaultWidth;
                horizontalWidgetRun.matchConstraintsType = i2;
                VerticalWidgetRun verticalWidgetRun = constraintWidget2.mVerticalRun;
                verticalWidgetRun.mDimensionBehavior = dimensionBehaviour10;
                int i3 = constraintWidget2.mMatchConstraintDefaultHeight;
                verticalWidgetRun.matchConstraintsType = i3;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour13 = ConstraintWidget.DimensionBehaviour.MATCH_PARENT;
                char c2 = c;
                if (dimensionBehaviour9 != dimensionBehaviour13) {
                    dimensionBehaviour = ConstraintWidget.DimensionBehaviour.FIXED;
                    f = 1.0f;
                    if (dimensionBehaviour9 != dimensionBehaviour && dimensionBehaviour9 != (dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT)) {
                        if (dimensionBehaviour9 == dimensionBehaviour12 || !(dimensionBehaviour10 == dimensionBehaviour2 || dimensionBehaviour10 == dimensionBehaviour)) {
                            ConstraintWidget.DimensionBehaviour dimensionBehaviour14 = dimensionBehaviour2;
                            dimensionBehaviour3 = dimensionBehaviour;
                            dimensionBehaviour4 = dimensionBehaviour12;
                            dimensionBehaviour5 = dimensionBehaviour14;
                            dimensionBehaviour6 = dimensionBehaviour10;
                        } else if (i2 == 3) {
                            if (dimensionBehaviour10 == dimensionBehaviour2) {
                                e(constraintWidget2, dimensionBehaviour2, 0, dimensionBehaviour2, 0);
                            }
                            int height = constraintWidget2.getHeight();
                            e(constraintWidget2, dimensionBehaviour, (int) ((height * constraintWidget2.mDimensionRatio) + 0.5f), dimensionBehaviour, height);
                            constraintWidget2.mHorizontalRun.c.resolve(constraintWidget2.getWidth());
                            constraintWidget2.mVerticalRun.c.resolve(constraintWidget2.getHeight());
                            constraintWidget2.measured = true;
                        } else {
                            ConstraintWidget.DimensionBehaviour dimensionBehaviour15 = dimensionBehaviour2;
                            dimensionBehaviour3 = dimensionBehaviour;
                            dimensionBehaviour4 = dimensionBehaviour12;
                            dimensionBehaviour5 = dimensionBehaviour15;
                            if (i2 == 1) {
                                e(constraintWidget2, dimensionBehaviour5, 0, dimensionBehaviour10, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                            } else {
                                dimensionBehaviour6 = dimensionBehaviour10;
                                if (i2 == 2) {
                                    ConstraintWidget.DimensionBehaviour dimensionBehaviour16 = constraintWidgetContainer.mListDimensionBehaviors[c2];
                                    if (dimensionBehaviour16 == dimensionBehaviour3 || dimensionBehaviour16 == dimensionBehaviour13) {
                                        e(constraintWidget2, dimensionBehaviour3, (int) ((constraintWidget2.mMatchConstraintPercentWidth * constraintWidgetContainer.getWidth()) + 0.5f), dimensionBehaviour6, constraintWidget2.getHeight());
                                        constraintWidget2.mHorizontalRun.c.resolve(constraintWidget2.getWidth());
                                        constraintWidget2.mVerticalRun.c.resolve(constraintWidget2.getHeight());
                                        constraintWidget2.measured = true;
                                    }
                                } else {
                                    ConstraintAnchor[] constraintAnchorArr = constraintWidget2.mListAnchors;
                                    if (constraintAnchorArr[c2].mTarget == null || constraintAnchorArr[1].mTarget == null) {
                                        e(constraintWidget2, dimensionBehaviour5, 0, dimensionBehaviour6, 0);
                                        constraintWidget2.mHorizontalRun.c.resolve(constraintWidget2.getWidth());
                                        constraintWidget2.mVerticalRun.c.resolve(constraintWidget2.getHeight());
                                        constraintWidget2.measured = true;
                                    }
                                }
                            }
                        }
                        if (dimensionBehaviour6 == dimensionBehaviour4 || !(dimensionBehaviour9 == dimensionBehaviour5 || dimensionBehaviour9 == dimensionBehaviour3)) {
                            dimensionBehaviour7 = dimensionBehaviour5;
                            dimensionBehaviour8 = dimensionBehaviour9;
                        } else if (i3 == 3) {
                            if (dimensionBehaviour9 == dimensionBehaviour5) {
                                e(constraintWidget2, dimensionBehaviour5, 0, dimensionBehaviour5, 0);
                            }
                            int width = constraintWidget2.getWidth();
                            float f2 = constraintWidget2.mDimensionRatio;
                            if (constraintWidget2.getDimensionRatioSide() == -1) {
                                f2 = f / f2;
                            }
                            e(constraintWidget2, dimensionBehaviour3, width, dimensionBehaviour3, (int) ((width * f2) + 0.5f));
                            constraintWidget2.mHorizontalRun.c.resolve(constraintWidget2.getWidth());
                            constraintWidget2.mVerticalRun.c.resolve(constraintWidget2.getHeight());
                            constraintWidget2.measured = true;
                        } else if (i3 == 1) {
                            e(constraintWidget2, dimensionBehaviour9, 0, dimensionBehaviour5, 0);
                            constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                        } else {
                            dimensionBehaviour7 = dimensionBehaviour5;
                            dimensionBehaviour8 = dimensionBehaviour9;
                            if (i3 == 2) {
                                ConstraintWidget.DimensionBehaviour dimensionBehaviour17 = constraintWidgetContainer.mListDimensionBehaviors[1];
                                if (dimensionBehaviour17 == dimensionBehaviour3 || dimensionBehaviour17 == dimensionBehaviour13) {
                                    e(constraintWidget2, dimensionBehaviour8, constraintWidget2.getWidth(), dimensionBehaviour3, (int) ((constraintWidget2.mMatchConstraintPercentHeight * constraintWidgetContainer.getHeight()) + 0.5f));
                                    constraintWidget2.mHorizontalRun.c.resolve(constraintWidget2.getWidth());
                                    constraintWidget2.mVerticalRun.c.resolve(constraintWidget2.getHeight());
                                    constraintWidget2.measured = true;
                                }
                            } else {
                                ConstraintAnchor[] constraintAnchorArr2 = constraintWidget2.mListAnchors;
                                if (constraintAnchorArr2[2].mTarget == null || constraintAnchorArr2[3].mTarget == null) {
                                    e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour6, 0);
                                    constraintWidget2.mHorizontalRun.c.resolve(constraintWidget2.getWidth());
                                    constraintWidget2.mVerticalRun.c.resolve(constraintWidget2.getHeight());
                                    constraintWidget2.measured = true;
                                }
                            }
                        }
                        if (dimensionBehaviour8 == dimensionBehaviour4 && dimensionBehaviour6 == dimensionBehaviour4) {
                            if (i2 != 1 || i3 == 1) {
                                e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour7, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                                constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                            } else if (i3 == 2 && i2 == 2) {
                                ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr2 = constraintWidgetContainer.mListDimensionBehaviors;
                                if (dimensionBehaviourArr2[c2] == dimensionBehaviour3 && dimensionBehaviourArr2[1] == dimensionBehaviour3) {
                                    e(constraintWidget2, dimensionBehaviour3, (int) ((constraintWidget2.mMatchConstraintPercentWidth * constraintWidgetContainer.getWidth()) + 0.5f), dimensionBehaviour3, (int) ((constraintWidget2.mMatchConstraintPercentHeight * constraintWidgetContainer.getHeight()) + 0.5f));
                                    constraintWidget2.mHorizontalRun.c.resolve(constraintWidget2.getWidth());
                                    constraintWidget2.mVerticalRun.c.resolve(constraintWidget2.getHeight());
                                    constraintWidget2.measured = true;
                                }
                            }
                        }
                    }
                    c = c2;
                } else {
                    f = 1.0f;
                }
                if (dimensionBehaviour10 == dimensionBehaviour13 || dimensionBehaviour10 == (dimensionBehaviour = ConstraintWidget.DimensionBehaviour.FIXED) || dimensionBehaviour10 == (dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT)) {
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour18 = dimensionBehaviour10;
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour19 = dimensionBehaviour9;
                    int width2 = constraintWidget2.getWidth();
                    if (dimensionBehaviour19 == dimensionBehaviour13) {
                        width2 = (constraintWidgetContainer.getWidth() - constraintWidget2.mLeft.mMargin) - constraintWidget2.mRight.mMargin;
                        dimensionBehaviour19 = ConstraintWidget.DimensionBehaviour.FIXED;
                    }
                    int i4 = width2;
                    int height2 = constraintWidget2.getHeight();
                    if (dimensionBehaviour18 == dimensionBehaviour13) {
                        height2 = (constraintWidgetContainer.getHeight() - constraintWidget2.mTop.mMargin) - constraintWidget2.mBottom.mMargin;
                        dimensionBehaviour18 = ConstraintWidget.DimensionBehaviour.FIXED;
                    }
                    e(constraintWidget2, dimensionBehaviour19, i4, dimensionBehaviour18, height2);
                    constraintWidget2.mHorizontalRun.c.resolve(constraintWidget2.getWidth());
                    constraintWidget2.mVerticalRun.c.resolve(constraintWidget2.getHeight());
                    constraintWidget2.measured = true;
                } else if (dimensionBehaviour9 == dimensionBehaviour12) {
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour110 = dimensionBehaviour2;
                    dimensionBehaviour3 = dimensionBehaviour;
                    dimensionBehaviour4 = dimensionBehaviour12;
                    dimensionBehaviour5 = dimensionBehaviour110;
                    dimensionBehaviour6 = dimensionBehaviour10;
                    if (dimensionBehaviour6 == dimensionBehaviour4) {
                        dimensionBehaviour7 = dimensionBehaviour5;
                        dimensionBehaviour8 = dimensionBehaviour9;
                        if (dimensionBehaviour8 == dimensionBehaviour4) {
                            if (i2 != 1) {
                                e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour7, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                                constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                            } else {
                                e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour7, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                                constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                            }
                        }
                    } else {
                        dimensionBehaviour7 = dimensionBehaviour5;
                        dimensionBehaviour8 = dimensionBehaviour9;
                        if (dimensionBehaviour8 == dimensionBehaviour4) {
                            if (i2 != 1) {
                                e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour7, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                                constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                            } else {
                                e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour7, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                                constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                            }
                        }
                    }
                } else {
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour111 = dimensionBehaviour2;
                    dimensionBehaviour3 = dimensionBehaviour;
                    dimensionBehaviour4 = dimensionBehaviour12;
                    dimensionBehaviour5 = dimensionBehaviour111;
                    dimensionBehaviour6 = dimensionBehaviour10;
                    if (dimensionBehaviour6 == dimensionBehaviour4) {
                        dimensionBehaviour7 = dimensionBehaviour5;
                        dimensionBehaviour8 = dimensionBehaviour9;
                        if (dimensionBehaviour8 == dimensionBehaviour4) {
                            if (i2 != 1) {
                                e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour7, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                                constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                            } else {
                                e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour7, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                                constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                            }
                        }
                    } else {
                        dimensionBehaviour7 = dimensionBehaviour5;
                        dimensionBehaviour8 = dimensionBehaviour9;
                        if (dimensionBehaviour8 == dimensionBehaviour4) {
                            if (i2 != 1) {
                                e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour7, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                                constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                            } else {
                                e(constraintWidget2, dimensionBehaviour7, 0, dimensionBehaviour7, 0);
                                constraintWidget2.mHorizontalRun.c.wrapValue = constraintWidget2.getWidth();
                                constraintWidget2.mVerticalRun.c.wrapValue = constraintWidget2.getHeight();
                            }
                        }
                    }
                }
                c = c2;
            }
        }
    }

    public void buildGraph(ArrayList<WidgetRun> arrayList) {
        arrayList.clear();
        ConstraintWidgetContainer constraintWidgetContainer = this.d;
        constraintWidgetContainer.mHorizontalRun.b();
        constraintWidgetContainer.mVerticalRun.b();
        arrayList.add(constraintWidgetContainer.mHorizontalRun);
        arrayList.add(constraintWidgetContainer.mVerticalRun);
        ArrayList<ConstraintWidget> arrayList2 = constraintWidgetContainer.mChildren;
        int size = arrayList2.size();
        HashSet hashSet = null;
        int i = 0;
        int i2 = 0;
        while (i2 < size) {
            ConstraintWidget constraintWidget = arrayList2.get(i2);
            i2++;
            ConstraintWidget constraintWidget2 = constraintWidget;
            if (constraintWidget2 instanceof Guideline) {
                Guideline guideline = (Guideline) constraintWidget2;
                WidgetRun lh0Var = new lh0(guideline);
                guideline.mHorizontalRun.b();
                guideline.mVerticalRun.b();
                lh0Var.orientation = guideline.getOrientation();
                arrayList.add(lh0Var);
            } else {
                if (constraintWidget2.isInHorizontalChain()) {
                    if (constraintWidget2.horizontalChainRun == null) {
                        constraintWidget2.horizontalChainRun = new ChainRun(constraintWidget2, 0);
                    }
                    if (hashSet == null) {
                        hashSet = new HashSet();
                    }
                    hashSet.add(constraintWidget2.horizontalChainRun);
                } else {
                    arrayList.add(constraintWidget2.mHorizontalRun);
                }
                if (constraintWidget2.isInVerticalChain()) {
                    if (constraintWidget2.verticalChainRun == null) {
                        constraintWidget2.verticalChainRun = new ChainRun(constraintWidget2, 1);
                    }
                    if (hashSet == null) {
                        hashSet = new HashSet();
                    }
                    hashSet.add(constraintWidget2.verticalChainRun);
                } else {
                    arrayList.add(constraintWidget2.mVerticalRun);
                }
                if (constraintWidget2 instanceof HelperWidget) {
                    arrayList.add(new wh0(constraintWidget2));
                }
            }
        }
        if (hashSet != null) {
            arrayList.addAll(hashSet);
        }
        int size2 = arrayList.size();
        int i3 = 0;
        while (i3 < size2) {
            WidgetRun widgetRun = arrayList.get(i3);
            i3++;
            widgetRun.b();
        }
        int size3 = arrayList.size();
        while (i < size3) {
            WidgetRun widgetRun2 = arrayList.get(i);
            i++;
            WidgetRun widgetRun3 = widgetRun2;
            if (widgetRun3.a != constraintWidgetContainer) {
                widgetRun3.a();
            }
        }
    }

    public final int c(ConstraintWidgetContainer constraintWidgetContainer, int i) {
        ArrayList arrayList;
        long wrapDimension;
        long j;
        ArrayList arrayList2 = this.h;
        int size = arrayList2.size();
        long j2 = 0;
        int i2 = 0;
        long jMax = 0;
        while (i2 < size) {
            WidgetRun widgetRun = ((vn1) arrayList2.get(i2)).a;
            if (!(widgetRun instanceof ChainRun) ? !(i != 0 ? (widgetRun instanceof VerticalWidgetRun) : (widgetRun instanceof HorizontalWidgetRun)) : ((ChainRun) widgetRun).orientation != i) {
                DependencyNode dependencyNode = (i == 0 ? constraintWidgetContainer.mHorizontalRun : constraintWidgetContainer.mVerticalRun).start;
                DependencyNode dependencyNode2 = (i == 0 ? constraintWidgetContainer.mHorizontalRun : constraintWidgetContainer.mVerticalRun).end;
                boolean zContains = widgetRun.start.g.contains(dependencyNode);
                boolean zContains2 = widgetRun.end.g.contains(dependencyNode2);
                long wrapDimension2 = widgetRun.getWrapDimension();
                if (zContains && zContains2) {
                    long jC = vn1.c(widgetRun.start, j2);
                    long jB = vn1.b(widgetRun.end, j2);
                    long j3 = jC - wrapDimension2;
                    int i3 = widgetRun.end.c;
                    arrayList = arrayList2;
                    if (j3 >= (-i3)) {
                        j3 += (long) i3;
                    }
                    long j4 = widgetRun.start.c;
                    long j5 = ((-jB) - wrapDimension2) - j4;
                    if (j5 >= j4) {
                        j5 -= j4;
                    }
                    float biasPercent = widgetRun.a.getBiasPercent(i);
                    if (biasPercent > qf.HUE_RED) {
                        j = (long) ((j3 / (1.0f - biasPercent)) + (j5 / biasPercent));
                    } else {
                        j = 0;
                    }
                    float f = j;
                    wrapDimension = (((long) widgetRun.start.c) + ((((long) ((f * biasPercent) + 0.5f)) + wrapDimension2) + ((long) b2.g(1.0f, biasPercent, f, 0.5f)))) - ((long) widgetRun.end.c);
                } else {
                    arrayList = arrayList2;
                    if (zContains) {
                        DependencyNode dependencyNode3 = widgetRun.start;
                        wrapDimension = Math.max(vn1.c(dependencyNode3, dependencyNode3.c), ((long) widgetRun.start.c) + wrapDimension2);
                    } else if (zContains2) {
                        DependencyNode dependencyNode4 = widgetRun.end;
                        wrapDimension = Math.max(-vn1.b(dependencyNode4, dependencyNode4.c), ((long) (-widgetRun.end.c)) + wrapDimension2);
                    } else {
                        wrapDimension = (widgetRun.getWrapDimension() + ((long) widgetRun.start.c)) - ((long) widgetRun.end.c);
                    }
                }
            } else {
                arrayList = arrayList2;
                wrapDimension = j2;
            }
            jMax = Math.max(jMax, wrapDimension);
            i2++;
            arrayList2 = arrayList;
            j2 = 0;
        }
        return (int) jMax;
    }

    public final void d(WidgetRun widgetRun, int i, ArrayList arrayList) {
        ArrayList arrayList2 = widgetRun.start.f;
        int size = arrayList2.size();
        int i2 = 0;
        int i3 = 0;
        while (i3 < size) {
            Object obj = arrayList2.get(i3);
            i3++;
            Dependency dependency = (Dependency) obj;
            if (dependency instanceof DependencyNode) {
                a((DependencyNode) dependency, i, widgetRun.end, arrayList, null);
            } else if (dependency instanceof WidgetRun) {
                a(((WidgetRun) dependency).start, i, widgetRun.end, arrayList, null);
            }
        }
        ArrayList arrayList3 = widgetRun.end.f;
        int size2 = arrayList3.size();
        int i4 = 0;
        while (i4 < size2) {
            Object obj2 = arrayList3.get(i4);
            i4++;
            Dependency dependency2 = (Dependency) obj2;
            if (dependency2 instanceof DependencyNode) {
                a((DependencyNode) dependency2, i, widgetRun.start, arrayList, null);
            } else if (dependency2 instanceof WidgetRun) {
                a(((WidgetRun) dependency2).end, i, widgetRun.start, arrayList, null);
            }
        }
        int i5 = i;
        if (i5 == 1) {
            ArrayList arrayList4 = ((VerticalWidgetRun) widgetRun).baseline.f;
            int size3 = arrayList4.size();
            while (i2 < size3) {
                Object obj3 = arrayList4.get(i2);
                i2++;
                Dependency dependency3 = (Dependency) obj3;
                if (dependency3 instanceof DependencyNode) {
                    a((DependencyNode) dependency3, i5, null, arrayList, null);
                }
                i5 = i;
            }
        }
    }

    public void defineTerminalWidgets(ConstraintWidget.DimensionBehaviour dimensionBehaviour, ConstraintWidget.DimensionBehaviour dimensionBehaviour2) {
        if (this.b) {
            buildGraph();
            ArrayList<ConstraintWidget> arrayList = this.a.mChildren;
            int size = arrayList.size();
            boolean z = false;
            int i = 0;
            while (i < size) {
                ConstraintWidget constraintWidget = arrayList.get(i);
                i++;
                ConstraintWidget constraintWidget2 = constraintWidget;
                boolean[] zArr = constraintWidget2.isTerminalWidget;
                zArr[0] = true;
                zArr[1] = true;
                if (constraintWidget2 instanceof Barrier) {
                    z = true;
                }
            }
            if (z) {
                return;
            }
            ArrayList arrayList2 = this.h;
            int size2 = arrayList2.size();
            int i2 = 0;
            while (i2 < size2) {
                Object obj = arrayList2.get(i2);
                i2++;
                vn1 vn1Var = (vn1) obj;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                boolean z2 = dimensionBehaviour == dimensionBehaviour3;
                boolean z3 = dimensionBehaviour2 == dimensionBehaviour3;
                WidgetRun widgetRun = vn1Var.a;
                if (z2 && (widgetRun instanceof HorizontalWidgetRun)) {
                    vn1.a(widgetRun, 0);
                }
                if (z3 && (widgetRun instanceof VerticalWidgetRun)) {
                    vn1.a(widgetRun, 1);
                }
            }
        }
    }

    public boolean directMeasure(boolean z) {
        boolean z2;
        boolean z3 = this.b;
        boolean z4 = false;
        ConstraintWidgetContainer constraintWidgetContainer = this.a;
        if (z3 || this.c) {
            ArrayList<ConstraintWidget> arrayList = constraintWidgetContainer.mChildren;
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                ConstraintWidget constraintWidget = arrayList.get(i);
                i++;
                ConstraintWidget constraintWidget2 = constraintWidget;
                constraintWidget2.ensureWidgetRuns();
                constraintWidget2.measured = false;
                constraintWidget2.mHorizontalRun.e();
                constraintWidget2.mVerticalRun.d();
            }
            constraintWidgetContainer.ensureWidgetRuns();
            constraintWidgetContainer.measured = false;
            constraintWidgetContainer.mHorizontalRun.e();
            constraintWidgetContainer.mVerticalRun.d();
            this.c = false;
        }
        b(this.d);
        constraintWidgetContainer.setX(0);
        constraintWidgetContainer.setY(0);
        ConstraintWidget.DimensionBehaviour dimensionBehaviour = constraintWidgetContainer.getDimensionBehaviour(0);
        ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = constraintWidgetContainer.getDimensionBehaviour(1);
        if (this.b) {
            buildGraph();
        }
        int x = constraintWidgetContainer.getX();
        int y = constraintWidgetContainer.getY();
        constraintWidgetContainer.mHorizontalRun.start.resolve(x);
        constraintWidgetContainer.mVerticalRun.start.resolve(y);
        measureWidgets();
        ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
        ArrayList arrayList2 = this.e;
        if (dimensionBehaviour == dimensionBehaviour3 || dimensionBehaviour2 == dimensionBehaviour3) {
            if (z) {
                int size2 = arrayList2.size();
                int i2 = 0;
                while (i2 < size2) {
                    Object obj = arrayList2.get(i2);
                    i2++;
                    if (!((WidgetRun) obj).c()) {
                        z = false;
                        break;
                    }
                }
            }
            if (z && dimensionBehaviour == ConstraintWidget.DimensionBehaviour.WRAP_CONTENT) {
                constraintWidgetContainer.setHorizontalDimensionBehaviour(ConstraintWidget.DimensionBehaviour.FIXED);
                constraintWidgetContainer.setWidth(c(constraintWidgetContainer, 0));
                constraintWidgetContainer.mHorizontalRun.c.resolve(constraintWidgetContainer.getWidth());
            }
            if (z && dimensionBehaviour2 == ConstraintWidget.DimensionBehaviour.WRAP_CONTENT) {
                constraintWidgetContainer.setVerticalDimensionBehaviour(ConstraintWidget.DimensionBehaviour.FIXED);
                constraintWidgetContainer.setHeight(c(constraintWidgetContainer, 1));
                constraintWidgetContainer.mVerticalRun.c.resolve(constraintWidgetContainer.getHeight());
            }
        }
        ConstraintWidget.DimensionBehaviour dimensionBehaviour4 = constraintWidgetContainer.mListDimensionBehaviors[0];
        ConstraintWidget.DimensionBehaviour dimensionBehaviour5 = ConstraintWidget.DimensionBehaviour.FIXED;
        if (dimensionBehaviour4 == dimensionBehaviour5 || dimensionBehaviour4 == ConstraintWidget.DimensionBehaviour.MATCH_PARENT) {
            int width = constraintWidgetContainer.getWidth() + x;
            constraintWidgetContainer.mHorizontalRun.end.resolve(width);
            constraintWidgetContainer.mHorizontalRun.c.resolve(width - x);
            measureWidgets();
            ConstraintWidget.DimensionBehaviour dimensionBehaviour6 = constraintWidgetContainer.mListDimensionBehaviors[1];
            if (dimensionBehaviour6 == dimensionBehaviour5 || dimensionBehaviour6 == ConstraintWidget.DimensionBehaviour.MATCH_PARENT) {
                int height = constraintWidgetContainer.getHeight() + y;
                constraintWidgetContainer.mVerticalRun.end.resolve(height);
                constraintWidgetContainer.mVerticalRun.c.resolve(height - y);
            }
            measureWidgets();
            z2 = true;
        } else {
            z2 = false;
        }
        int size3 = arrayList2.size();
        int i3 = 0;
        while (i3 < size3) {
            Object obj2 = arrayList2.get(i3);
            i3++;
            WidgetRun widgetRun = (WidgetRun) obj2;
            if (widgetRun.a != constraintWidgetContainer || widgetRun.d) {
                widgetRun.applyToWidget();
            }
        }
        int size4 = arrayList2.size();
        int i4 = 0;
        while (i4 < size4) {
            Object obj3 = arrayList2.get(i4);
            i4++;
            WidgetRun widgetRun2 = (WidgetRun) obj3;
            if (z2 || widgetRun2.a != constraintWidgetContainer) {
                if (!widgetRun2.start.resolved || ((!widgetRun2.end.resolved && !(widgetRun2 instanceof lh0)) || (!widgetRun2.c.resolved && !(widgetRun2 instanceof ChainRun) && !(widgetRun2 instanceof lh0)))) {
                    constraintWidgetContainer.setHorizontalDimensionBehaviour(dimensionBehaviour);
                    constraintWidgetContainer.setVerticalDimensionBehaviour(dimensionBehaviour2);
                    return z4;
                }
            }
        }
        z4 = true;
        constraintWidgetContainer.setHorizontalDimensionBehaviour(dimensionBehaviour);
        constraintWidgetContainer.setVerticalDimensionBehaviour(dimensionBehaviour2);
        return z4;
    }

    public boolean directMeasureSetup(boolean z) {
        boolean z2 = this.b;
        ConstraintWidgetContainer constraintWidgetContainer = this.a;
        if (z2) {
            ArrayList<ConstraintWidget> arrayList = constraintWidgetContainer.mChildren;
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                ConstraintWidget constraintWidget = arrayList.get(i);
                i++;
                ConstraintWidget constraintWidget2 = constraintWidget;
                constraintWidget2.ensureWidgetRuns();
                constraintWidget2.measured = false;
                HorizontalWidgetRun horizontalWidgetRun = constraintWidget2.mHorizontalRun;
                horizontalWidgetRun.c.resolved = false;
                horizontalWidgetRun.d = false;
                horizontalWidgetRun.e();
                VerticalWidgetRun verticalWidgetRun = constraintWidget2.mVerticalRun;
                verticalWidgetRun.c.resolved = false;
                verticalWidgetRun.d = false;
                verticalWidgetRun.d();
            }
            constraintWidgetContainer.ensureWidgetRuns();
            constraintWidgetContainer.measured = false;
            HorizontalWidgetRun horizontalWidgetRun2 = constraintWidgetContainer.mHorizontalRun;
            horizontalWidgetRun2.c.resolved = false;
            horizontalWidgetRun2.d = false;
            horizontalWidgetRun2.e();
            VerticalWidgetRun verticalWidgetRun2 = constraintWidgetContainer.mVerticalRun;
            verticalWidgetRun2.c.resolved = false;
            verticalWidgetRun2.d = false;
            verticalWidgetRun2.d();
            buildGraph();
        }
        b(this.d);
        constraintWidgetContainer.setX(0);
        constraintWidgetContainer.setY(0);
        constraintWidgetContainer.mHorizontalRun.start.resolve(0);
        constraintWidgetContainer.mVerticalRun.start.resolve(0);
        return true;
    }

    /* JADX WARN: Code duplicated, block: B:36:0x00a4  */
    public boolean directMeasureWithOrientation(boolean z, int i) {
        boolean z2;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour;
        ConstraintWidgetContainer constraintWidgetContainer = this.a;
        boolean z3 = false;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = constraintWidgetContainer.getDimensionBehaviour(0);
        ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = constraintWidgetContainer.getDimensionBehaviour(1);
        int x = constraintWidgetContainer.getX();
        int y = constraintWidgetContainer.getY();
        ArrayList arrayList = this.e;
        if (z && (dimensionBehaviour2 == (dimensionBehaviour = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT) || dimensionBehaviour3 == dimensionBehaviour)) {
            int size = arrayList.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                WidgetRun widgetRun = (WidgetRun) obj;
                if (widgetRun.orientation == i && !widgetRun.c()) {
                    z = false;
                    break;
                }
            }
            if (i == 0) {
                if (z && dimensionBehaviour2 == ConstraintWidget.DimensionBehaviour.WRAP_CONTENT) {
                    constraintWidgetContainer.setHorizontalDimensionBehaviour(ConstraintWidget.DimensionBehaviour.FIXED);
                    constraintWidgetContainer.setWidth(c(constraintWidgetContainer, 0));
                    constraintWidgetContainer.mHorizontalRun.c.resolve(constraintWidgetContainer.getWidth());
                }
            } else if (z && dimensionBehaviour3 == ConstraintWidget.DimensionBehaviour.WRAP_CONTENT) {
                constraintWidgetContainer.setVerticalDimensionBehaviour(ConstraintWidget.DimensionBehaviour.FIXED);
                constraintWidgetContainer.setHeight(c(constraintWidgetContainer, 1));
                constraintWidgetContainer.mVerticalRun.c.resolve(constraintWidgetContainer.getHeight());
            }
        }
        ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr = constraintWidgetContainer.mListDimensionBehaviors;
        if (i == 0) {
            ConstraintWidget.DimensionBehaviour dimensionBehaviour4 = dimensionBehaviourArr[0];
            if (dimensionBehaviour4 == ConstraintWidget.DimensionBehaviour.FIXED || dimensionBehaviour4 == ConstraintWidget.DimensionBehaviour.MATCH_PARENT) {
                int width = constraintWidgetContainer.getWidth() + x;
                constraintWidgetContainer.mHorizontalRun.end.resolve(width);
                constraintWidgetContainer.mHorizontalRun.c.resolve(width - x);
                z2 = true;
            } else {
                z2 = false;
            }
        } else {
            ConstraintWidget.DimensionBehaviour dimensionBehaviour5 = dimensionBehaviourArr[1];
            if (dimensionBehaviour5 == ConstraintWidget.DimensionBehaviour.FIXED || dimensionBehaviour5 == ConstraintWidget.DimensionBehaviour.MATCH_PARENT) {
                int height = constraintWidgetContainer.getHeight() + y;
                constraintWidgetContainer.mVerticalRun.end.resolve(height);
                constraintWidgetContainer.mVerticalRun.c.resolve(height - y);
                z2 = true;
            } else {
                z2 = false;
            }
        }
        measureWidgets();
        int size2 = arrayList.size();
        int i3 = 0;
        while (i3 < size2) {
            Object obj2 = arrayList.get(i3);
            i3++;
            WidgetRun widgetRun2 = (WidgetRun) obj2;
            if (widgetRun2.orientation == i && (widgetRun2.a != constraintWidgetContainer || widgetRun2.d)) {
                widgetRun2.applyToWidget();
            }
        }
        int size3 = arrayList.size();
        int i4 = 0;
        while (i4 < size3) {
            Object obj3 = arrayList.get(i4);
            i4++;
            WidgetRun widgetRun3 = (WidgetRun) obj3;
            if (widgetRun3.orientation == i && (z2 || widgetRun3.a != constraintWidgetContainer)) {
                if (!widgetRun3.start.resolved || !widgetRun3.end.resolved || (!(widgetRun3 instanceof ChainRun) && !widgetRun3.c.resolved)) {
                    constraintWidgetContainer.setHorizontalDimensionBehaviour(dimensionBehaviour2);
                    constraintWidgetContainer.setVerticalDimensionBehaviour(dimensionBehaviour3);
                    return z3;
                }
            }
        }
        z3 = true;
        constraintWidgetContainer.setHorizontalDimensionBehaviour(dimensionBehaviour2);
        constraintWidgetContainer.setVerticalDimensionBehaviour(dimensionBehaviour3);
        return z3;
    }

    public final void e(ConstraintWidget constraintWidget, ConstraintWidget.DimensionBehaviour dimensionBehaviour, int i, ConstraintWidget.DimensionBehaviour dimensionBehaviour2, int i2) {
        BasicMeasure.Measure measure = this.g;
        measure.horizontalBehavior = dimensionBehaviour;
        measure.verticalBehavior = dimensionBehaviour2;
        measure.horizontalDimension = i;
        measure.verticalDimension = i2;
        this.f.b(constraintWidget, measure);
        constraintWidget.setWidth(measure.measuredWidth);
        constraintWidget.setHeight(measure.measuredHeight);
        constraintWidget.setHasBaseline(measure.measuredHasBaseline);
        constraintWidget.setBaselineDistance(measure.measuredBaseline);
    }

    public void invalidateGraph() {
        this.b = true;
    }

    public void invalidateMeasures() {
        this.c = true;
    }

    public void measureWidgets() {
        DependencyGraph dependencyGraph;
        lf lfVar;
        ArrayList<ConstraintWidget> arrayList = this.a.mChildren;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            ConstraintWidget constraintWidget = arrayList.get(i);
            i++;
            ConstraintWidget constraintWidget2 = constraintWidget;
            if (!constraintWidget2.measured) {
                ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr = constraintWidget2.mListDimensionBehaviors;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour = dimensionBehaviourArr[0];
                ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = dimensionBehaviourArr[1];
                int i2 = constraintWidget2.mMatchConstraintDefaultWidth;
                int i3 = constraintWidget2.mMatchConstraintDefaultHeight;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                boolean z = dimensionBehaviour == dimensionBehaviour3 || (dimensionBehaviour == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT && i2 == 1);
                boolean z2 = dimensionBehaviour2 == dimensionBehaviour3 || (dimensionBehaviour2 == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT && i3 == 1);
                cz czVar = constraintWidget2.mHorizontalRun.c;
                boolean z3 = czVar.resolved;
                cz czVar2 = constraintWidget2.mVerticalRun.c;
                boolean z4 = czVar2.resolved;
                if (z3 && z4) {
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour4 = ConstraintWidget.DimensionBehaviour.FIXED;
                    dependencyGraph = this;
                    dependencyGraph.e(constraintWidget2, dimensionBehaviour4, czVar.value, dimensionBehaviour4, czVar2.value);
                    constraintWidget2.measured = true;
                } else {
                    if (z3 && z2) {
                        this.e(constraintWidget2, ConstraintWidget.DimensionBehaviour.FIXED, czVar.value, dimensionBehaviour3, czVar2.value);
                        ConstraintWidget.DimensionBehaviour dimensionBehaviour5 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                        VerticalWidgetRun verticalWidgetRun = constraintWidget2.mVerticalRun;
                        if (dimensionBehaviour2 == dimensionBehaviour5) {
                            verticalWidgetRun.c.wrapValue = constraintWidget2.getHeight();
                        } else {
                            verticalWidgetRun.c.resolve(constraintWidget2.getHeight());
                            constraintWidget2.measured = true;
                        }
                    } else if (z4 && z) {
                        dependencyGraph = this;
                        dependencyGraph.e(constraintWidget2, dimensionBehaviour3, czVar.value, ConstraintWidget.DimensionBehaviour.FIXED, czVar2.value);
                        ConstraintWidget.DimensionBehaviour dimensionBehaviour6 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                        HorizontalWidgetRun horizontalWidgetRun = constraintWidget2.mHorizontalRun;
                        if (dimensionBehaviour == dimensionBehaviour6) {
                            horizontalWidgetRun.c.wrapValue = constraintWidget2.getWidth();
                        } else {
                            horizontalWidgetRun.c.resolve(constraintWidget2.getWidth());
                            constraintWidget2.measured = true;
                        }
                    }
                    dependencyGraph = this;
                }
                if (constraintWidget2.measured && (lfVar = constraintWidget2.mVerticalRun.e) != null) {
                    lfVar.resolve(constraintWidget2.getBaselineDistance());
                }
                this = dependencyGraph;
            }
        }
    }

    public void setMeasurer(BasicMeasure.Measurer measurer) {
        this.f = measurer;
    }

    public void buildGraph() {
        buildGraph(this.e);
        ArrayList arrayList = this.h;
        arrayList.clear();
        vn1.index = 0;
        ConstraintWidgetContainer constraintWidgetContainer = this.a;
        d(constraintWidgetContainer.mHorizontalRun, 0, arrayList);
        d(constraintWidgetContainer.mVerticalRun, 1, arrayList);
        this.b = false;
    }
}
