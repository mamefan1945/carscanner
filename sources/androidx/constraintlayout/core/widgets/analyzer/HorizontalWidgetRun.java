package androidx.constraintlayout.core.widgets.analyzer;

import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.Helper;
import defpackage.cz;
import defpackage.hy;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class HorizontalWidgetRun extends WidgetRun {
    public static final int[] e = new int[2];

    public HorizontalWidgetRun(ConstraintWidget constraintWidget) {
        super(constraintWidget);
        this.start.b = hy.LEFT;
        this.end.b = hy.RIGHT;
        this.orientation = 0;
    }

    public static void d(int[] iArr, int i, int i2, int i3, int i4, float f, int i5) {
        int i6 = i2 - i;
        int i7 = i4 - i3;
        if (i5 != -1) {
            if (i5 == 0) {
                iArr[0] = (int) ((i7 * f) + 0.5f);
                iArr[1] = i7;
                return;
            } else {
                if (i5 != 1) {
                    return;
                }
                iArr[0] = i6;
                iArr[1] = (int) ((i6 * f) + 0.5f);
                return;
            }
        }
        int i8 = (int) ((i7 * f) + 0.5f);
        int i9 = (int) ((i6 / f) + 0.5f);
        if (i8 <= i6) {
            iArr[0] = i8;
            iArr[1] = i7;
        } else if (i9 <= i7) {
            iArr[0] = i6;
            iArr[1] = i9;
        }
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final void a() {
        ConstraintWidget parent;
        ConstraintWidget parent2;
        ConstraintWidget constraintWidget = this.a;
        boolean z = constraintWidget.measured;
        cz czVar = this.c;
        if (z) {
            czVar.resolve(constraintWidget.getWidth());
        }
        boolean z2 = czVar.resolved;
        ArrayList arrayList = czVar.f;
        ArrayList arrayList2 = czVar.g;
        if (z2) {
            ConstraintWidget.DimensionBehaviour dimensionBehaviour = this.mDimensionBehavior;
            ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.MATCH_PARENT;
            if (dimensionBehaviour == dimensionBehaviour2 && (parent = this.a.getParent()) != null && (parent.getHorizontalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.FIXED || parent.getHorizontalDimensionBehaviour() == dimensionBehaviour2)) {
                addTarget(this.start, parent.mHorizontalRun.start, this.a.mLeft.getMargin());
                addTarget(this.end, parent.mHorizontalRun.end, -this.a.mRight.getMargin());
                return;
            }
        } else {
            ConstraintWidget.DimensionBehaviour horizontalDimensionBehaviour = this.a.getHorizontalDimensionBehaviour();
            this.mDimensionBehavior = horizontalDimensionBehaviour;
            if (horizontalDimensionBehaviour != ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = ConstraintWidget.DimensionBehaviour.MATCH_PARENT;
                if (horizontalDimensionBehaviour == dimensionBehaviour3 && (parent2 = this.a.getParent()) != null && (parent2.getHorizontalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.FIXED || parent2.getHorizontalDimensionBehaviour() == dimensionBehaviour3)) {
                    int width = (parent2.getWidth() - this.a.mLeft.getMargin()) - this.a.mRight.getMargin();
                    addTarget(this.start, parent2.mHorizontalRun.start, this.a.mLeft.getMargin());
                    addTarget(this.end, parent2.mHorizontalRun.end, -this.a.mRight.getMargin());
                    czVar.resolve(width);
                    return;
                }
                if (this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.FIXED) {
                    czVar.resolve(this.a.getWidth());
                }
            }
        }
        if (czVar.resolved) {
            ConstraintWidget constraintWidget2 = this.a;
            if (constraintWidget2.measured) {
                ConstraintAnchor[] constraintAnchorArr = constraintWidget2.mListAnchors;
                ConstraintAnchor constraintAnchor = constraintAnchorArr[0];
                ConstraintAnchor constraintAnchor2 = constraintAnchor.mTarget;
                if (constraintAnchor2 != null && constraintAnchorArr[1].mTarget != null) {
                    if (constraintWidget2.isInHorizontalChain()) {
                        this.start.c = this.a.mListAnchors[0].getMargin();
                        this.end.c = -this.a.mListAnchors[1].getMargin();
                        return;
                    }
                    DependencyNode target = getTarget(this.a.mListAnchors[0]);
                    if (target != null) {
                        addTarget(this.start, target, this.a.mListAnchors[0].getMargin());
                    }
                    DependencyNode target2 = getTarget(this.a.mListAnchors[1]);
                    if (target2 != null) {
                        addTarget(this.end, target2, -this.a.mListAnchors[1].getMargin());
                    }
                    this.start.delegateToWidgetRun = true;
                    this.end.delegateToWidgetRun = true;
                    return;
                }
                if (constraintAnchor2 != null) {
                    DependencyNode target3 = getTarget(constraintAnchor);
                    if (target3 != null) {
                        addTarget(this.start, target3, this.a.mListAnchors[0].getMargin());
                        addTarget(this.end, this.start, czVar.value);
                        return;
                    }
                    return;
                }
                ConstraintAnchor constraintAnchor3 = constraintAnchorArr[1];
                if (constraintAnchor3.mTarget != null) {
                    DependencyNode target4 = getTarget(constraintAnchor3);
                    if (target4 != null) {
                        addTarget(this.end, target4, -this.a.mListAnchors[1].getMargin());
                        addTarget(this.start, this.end, -czVar.value);
                        return;
                    }
                    return;
                }
                if ((constraintWidget2 instanceof Helper) || constraintWidget2.getParent() == null || this.a.getAnchor(ConstraintAnchor.Type.CENTER).mTarget != null) {
                    return;
                }
                addTarget(this.start, this.a.getParent().mHorizontalRun.start, this.a.getX());
                addTarget(this.end, this.start, czVar.value);
                return;
            }
        }
        if (this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
            ConstraintWidget constraintWidget3 = this.a;
            int i = constraintWidget3.mMatchConstraintDefaultWidth;
            if (i == 2) {
                ConstraintWidget parent3 = constraintWidget3.getParent();
                if (parent3 != null) {
                    cz czVar2 = parent3.mVerticalRun.c;
                    arrayList2.add(czVar2);
                    czVar2.f.add(czVar);
                    czVar.delegateToWidgetRun = true;
                    arrayList.add(this.start);
                    arrayList.add(this.end);
                }
            } else if (i == 3) {
                if (constraintWidget3.mMatchConstraintDefaultHeight == 3) {
                    this.start.updateDelegate = this;
                    this.end.updateDelegate = this;
                    VerticalWidgetRun verticalWidgetRun = constraintWidget3.mVerticalRun;
                    verticalWidgetRun.start.updateDelegate = this;
                    verticalWidgetRun.end.updateDelegate = this;
                    czVar.updateDelegate = this;
                    if (constraintWidget3.isInVerticalChain()) {
                        arrayList2.add(this.a.mVerticalRun.c);
                        this.a.mVerticalRun.c.f.add(czVar);
                        VerticalWidgetRun verticalWidgetRun2 = this.a.mVerticalRun;
                        verticalWidgetRun2.c.updateDelegate = this;
                        arrayList2.add(verticalWidgetRun2.start);
                        arrayList2.add(this.a.mVerticalRun.end);
                        this.a.mVerticalRun.start.f.add(czVar);
                        this.a.mVerticalRun.end.f.add(czVar);
                    } else {
                        boolean zIsInHorizontalChain = this.a.isInHorizontalChain();
                        ConstraintWidget constraintWidget4 = this.a;
                        if (zIsInHorizontalChain) {
                            constraintWidget4.mVerticalRun.c.g.add(czVar);
                            arrayList.add(this.a.mVerticalRun.c);
                        } else {
                            constraintWidget4.mVerticalRun.c.g.add(czVar);
                        }
                    }
                } else {
                    cz czVar3 = constraintWidget3.mVerticalRun.c;
                    arrayList2.add(czVar3);
                    czVar3.f.add(czVar);
                    this.a.mVerticalRun.start.f.add(czVar);
                    this.a.mVerticalRun.end.f.add(czVar);
                    czVar.delegateToWidgetRun = true;
                    arrayList.add(this.start);
                    arrayList.add(this.end);
                    this.start.g.add(czVar);
                    this.end.g.add(czVar);
                }
            }
        }
        ConstraintWidget constraintWidget5 = this.a;
        ConstraintAnchor[] constraintAnchorArr2 = constraintWidget5.mListAnchors;
        ConstraintAnchor constraintAnchor4 = constraintAnchorArr2[0];
        ConstraintAnchor constraintAnchor5 = constraintAnchor4.mTarget;
        if (constraintAnchor5 != null && constraintAnchorArr2[1].mTarget != null) {
            if (constraintWidget5.isInHorizontalChain()) {
                this.start.c = this.a.mListAnchors[0].getMargin();
                this.end.c = -this.a.mListAnchors[1].getMargin();
                return;
            }
            DependencyNode target5 = getTarget(this.a.mListAnchors[0]);
            DependencyNode target6 = getTarget(this.a.mListAnchors[1]);
            if (target5 != null) {
                target5.addDependency(this);
            }
            if (target6 != null) {
                target6.addDependency(this);
            }
            this.mRunType = WidgetRun.RunType.CENTER;
            return;
        }
        if (constraintAnchor5 != null) {
            DependencyNode target7 = getTarget(constraintAnchor4);
            if (target7 != null) {
                addTarget(this.start, target7, this.a.mListAnchors[0].getMargin());
                addTarget(this.end, this.start, 1, czVar);
                return;
            }
            return;
        }
        ConstraintAnchor constraintAnchor6 = constraintAnchorArr2[1];
        if (constraintAnchor6.mTarget != null) {
            DependencyNode target8 = getTarget(constraintAnchor6);
            if (target8 != null) {
                addTarget(this.end, target8, -this.a.mListAnchors[1].getMargin());
                addTarget(this.start, this.end, -1, czVar);
                return;
            }
            return;
        }
        if ((constraintWidget5 instanceof Helper) || constraintWidget5.getParent() == null) {
            return;
        }
        addTarget(this.start, this.a.getParent().mHorizontalRun.start, this.a.getX());
        addTarget(this.end, this.start, 1, czVar);
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public void applyToWidget() {
        DependencyNode dependencyNode = this.start;
        if (dependencyNode.resolved) {
            this.a.setX(dependencyNode.value);
        }
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final void b() {
        this.b = null;
        this.start.clear();
        this.end.clear();
        this.c.clear();
        this.d = false;
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final boolean c() {
        return this.mDimensionBehavior != ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT || this.a.mMatchConstraintDefaultWidth == 0;
    }

    public final void e() {
        this.d = false;
        this.start.clear();
        this.start.resolved = false;
        this.end.clear();
        this.end.resolved = false;
        this.c.resolved = false;
    }

    public final String toString() {
        return "HorizontalRun " + this.a.getDebugName();
    }

    /* JADX WARN: Code duplicated, block: B:122:0x02b8  */
    /* JADX WARN: Code duplicated, block: B:124:0x02c7  */
    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun, androidx.constraintlayout.core.widgets.analyzer.Dependency
    public final void update(Dependency dependency) {
        int limitedDimension;
        int i;
        int limitedDimension2;
        float f;
        float dimensionRatio;
        int dimensionRatio2;
        int i2 = a.a[this.mRunType.ordinal()];
        if (i2 == 1) {
            updateRunStart(dependency);
        } else if (i2 == 2) {
            updateRunEnd(dependency);
        } else if (i2 == 3) {
            ConstraintWidget constraintWidget = this.a;
            updateRunCenter(dependency, constraintWidget.mLeft, constraintWidget.mRight, 0);
            return;
        }
        cz czVar = this.c;
        if (!czVar.resolved && this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
            ConstraintWidget constraintWidget2 = this.a;
            int i3 = constraintWidget2.mMatchConstraintDefaultWidth;
            if (i3 == 2) {
                ConstraintWidget parent = constraintWidget2.getParent();
                if (parent != null) {
                    cz czVar2 = parent.mHorizontalRun.c;
                    if (czVar2.resolved) {
                        czVar.resolve((int) ((czVar2.value * this.a.mMatchConstraintPercentWidth) + 0.5f));
                    }
                }
            } else if (i3 == 3) {
                int i4 = constraintWidget2.mMatchConstraintDefaultHeight;
                if (i4 == 0 || i4 == 3) {
                    VerticalWidgetRun verticalWidgetRun = constraintWidget2.mVerticalRun;
                    DependencyNode dependencyNode = verticalWidgetRun.start;
                    DependencyNode dependencyNode2 = verticalWidgetRun.end;
                    boolean z = constraintWidget2.mLeft.mTarget != null;
                    boolean z2 = constraintWidget2.mTop.mTarget != null;
                    boolean z3 = constraintWidget2.mRight.mTarget != null;
                    boolean z4 = constraintWidget2.mBottom.mTarget != null;
                    int dimensionRatioSide = constraintWidget2.getDimensionRatioSide();
                    if (z && z2 && z3 && z4) {
                        float dimensionRatio3 = this.a.getDimensionRatio();
                        boolean z5 = dependencyNode.resolved;
                        ArrayList arrayList = dependencyNode.g;
                        int[] iArr = e;
                        if (z5 && dependencyNode2.resolved) {
                            DependencyNode dependencyNode3 = this.start;
                            if (dependencyNode3.readyToSolve && this.end.readyToSolve) {
                                d(iArr, ((DependencyNode) dependencyNode3.g.get(0)).value + this.start.c, ((DependencyNode) this.end.g.get(0)).value - this.end.c, dependencyNode.value + dependencyNode.c, dependencyNode2.value - dependencyNode2.c, dimensionRatio3, dimensionRatioSide);
                                czVar.resolve(iArr[0]);
                                this.a.mVerticalRun.c.resolve(iArr[1]);
                                return;
                            }
                            return;
                        }
                        DependencyNode dependencyNode4 = this.start;
                        if (dependencyNode4.resolved) {
                            DependencyNode dependencyNode5 = this.end;
                            if (dependencyNode5.resolved) {
                                if (!dependencyNode.readyToSolve || !dependencyNode2.readyToSolve) {
                                    return;
                                }
                                d(iArr, dependencyNode4.value + dependencyNode4.c, dependencyNode5.value - dependencyNode5.c, ((DependencyNode) arrayList.get(0)).value + dependencyNode.c, ((DependencyNode) dependencyNode2.g.get(0)).value - dependencyNode2.c, dimensionRatio3, dimensionRatioSide);
                                czVar.resolve(iArr[0]);
                                this.a.mVerticalRun.c.resolve(iArr[1]);
                            }
                        }
                        DependencyNode dependencyNode6 = this.start;
                        if (!dependencyNode6.readyToSolve || !this.end.readyToSolve || !dependencyNode.readyToSolve || !dependencyNode2.readyToSolve) {
                            return;
                        }
                        d(iArr, ((DependencyNode) dependencyNode6.g.get(0)).value + this.start.c, ((DependencyNode) this.end.g.get(0)).value - this.end.c, ((DependencyNode) arrayList.get(0)).value + dependencyNode.c, ((DependencyNode) dependencyNode2.g.get(0)).value - dependencyNode2.c, dimensionRatio3, dimensionRatioSide);
                        czVar.resolve(iArr[0]);
                        this.a.mVerticalRun.c.resolve(iArr[1]);
                    } else if (z && z3) {
                        if (!this.start.readyToSolve || !this.end.readyToSolve) {
                            return;
                        }
                        float dimensionRatio4 = this.a.getDimensionRatio();
                        int i5 = ((DependencyNode) this.start.g.get(0)).value + this.start.c;
                        int i6 = ((DependencyNode) this.end.g.get(0)).value - this.end.c;
                        if (dimensionRatioSide == -1 || dimensionRatioSide == 0) {
                            int limitedDimension3 = getLimitedDimension(i6 - i5, 0);
                            int i7 = (int) ((limitedDimension3 * dimensionRatio4) + 0.5f);
                            int limitedDimension4 = getLimitedDimension(i7, 1);
                            if (i7 != limitedDimension4) {
                                limitedDimension3 = (int) ((limitedDimension4 / dimensionRatio4) + 0.5f);
                            }
                            czVar.resolve(limitedDimension3);
                            this.a.mVerticalRun.c.resolve(limitedDimension4);
                        } else if (dimensionRatioSide == 1) {
                            int limitedDimension5 = getLimitedDimension(i6 - i5, 0);
                            int i8 = (int) ((limitedDimension5 / dimensionRatio4) + 0.5f);
                            int limitedDimension6 = getLimitedDimension(i8, 1);
                            if (i8 != limitedDimension6) {
                                limitedDimension5 = (int) ((limitedDimension6 * dimensionRatio4) + 0.5f);
                            }
                            czVar.resolve(limitedDimension5);
                            this.a.mVerticalRun.c.resolve(limitedDimension6);
                        }
                    } else if (z2 && z4) {
                        if (!dependencyNode.readyToSolve || !dependencyNode2.readyToSolve) {
                            return;
                        }
                        float dimensionRatio5 = this.a.getDimensionRatio();
                        int i9 = ((DependencyNode) dependencyNode.g.get(0)).value + dependencyNode.c;
                        int i10 = ((DependencyNode) dependencyNode2.g.get(0)).value - dependencyNode2.c;
                        if (dimensionRatioSide == -1) {
                            limitedDimension = getLimitedDimension(i10 - i9, 1);
                            i = (int) ((limitedDimension / dimensionRatio5) + 0.5f);
                            limitedDimension2 = getLimitedDimension(i, 0);
                            if (i != limitedDimension2) {
                                limitedDimension = (int) ((limitedDimension2 * dimensionRatio5) + 0.5f);
                            }
                            czVar.resolve(limitedDimension2);
                            this.a.mVerticalRun.c.resolve(limitedDimension);
                        } else if (dimensionRatioSide == 0) {
                            int limitedDimension7 = getLimitedDimension(i10 - i9, 1);
                            int i11 = (int) ((limitedDimension7 * dimensionRatio5) + 0.5f);
                            int limitedDimension8 = getLimitedDimension(i11, 0);
                            if (i11 != limitedDimension8) {
                                limitedDimension7 = (int) ((limitedDimension8 / dimensionRatio5) + 0.5f);
                            }
                            czVar.resolve(limitedDimension8);
                            this.a.mVerticalRun.c.resolve(limitedDimension7);
                        } else if (dimensionRatioSide == 1) {
                            limitedDimension = getLimitedDimension(i10 - i9, 1);
                            i = (int) ((limitedDimension / dimensionRatio5) + 0.5f);
                            limitedDimension2 = getLimitedDimension(i, 0);
                            if (i != limitedDimension2) {
                                limitedDimension = (int) ((limitedDimension2 * dimensionRatio5) + 0.5f);
                            }
                            czVar.resolve(limitedDimension2);
                            this.a.mVerticalRun.c.resolve(limitedDimension);
                        }
                    }
                } else {
                    int dimensionRatioSide2 = constraintWidget2.getDimensionRatioSide();
                    if (dimensionRatioSide2 != -1) {
                        if (dimensionRatioSide2 == 0) {
                            ConstraintWidget constraintWidget3 = this.a;
                            dimensionRatio2 = (int) ((constraintWidget3.mVerticalRun.c.value / constraintWidget3.getDimensionRatio()) + 0.5f);
                        } else if (dimensionRatioSide2 != 1) {
                            dimensionRatio2 = 0;
                        } else {
                            ConstraintWidget constraintWidget4 = this.a;
                            f = constraintWidget4.mVerticalRun.c.value;
                            dimensionRatio = constraintWidget4.getDimensionRatio();
                        }
                        czVar.resolve(dimensionRatio2);
                    } else {
                        ConstraintWidget constraintWidget5 = this.a;
                        f = constraintWidget5.mVerticalRun.c.value;
                        dimensionRatio = constraintWidget5.getDimensionRatio();
                    }
                    dimensionRatio2 = (int) ((dimensionRatio * f) + 0.5f);
                    czVar.resolve(dimensionRatio2);
                }
            }
        }
        DependencyNode dependencyNode7 = this.start;
        if (dependencyNode7.readyToSolve) {
            DependencyNode dependencyNode8 = this.end;
            if (dependencyNode8.readyToSolve) {
                if (dependencyNode7.resolved && dependencyNode8.resolved && czVar.resolved) {
                    return;
                }
                if (!czVar.resolved && this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                    ConstraintWidget constraintWidget6 = this.a;
                    if (constraintWidget6.mMatchConstraintDefaultWidth == 0 && !constraintWidget6.isInHorizontalChain()) {
                        DependencyNode dependencyNode9 = (DependencyNode) this.start.g.get(0);
                        DependencyNode dependencyNode10 = (DependencyNode) this.end.g.get(0);
                        int i12 = dependencyNode9.value;
                        DependencyNode dependencyNode11 = this.start;
                        int i13 = i12 + dependencyNode11.c;
                        int i14 = dependencyNode10.value + this.end.c;
                        dependencyNode11.resolve(i13);
                        this.end.resolve(i14);
                        czVar.resolve(i14 - i13);
                        return;
                    }
                }
                if (!czVar.resolved && this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT && this.matchConstraintsType == 1 && this.start.g.size() > 0 && this.end.g.size() > 0) {
                    int iMin = Math.min((((DependencyNode) this.end.g.get(0)).value + this.end.c) - (((DependencyNode) this.start.g.get(0)).value + this.start.c), czVar.wrapValue);
                    ConstraintWidget constraintWidget7 = this.a;
                    int i15 = constraintWidget7.mMatchConstraintMaxWidth;
                    int iMax = Math.max(constraintWidget7.mMatchConstraintMinWidth, iMin);
                    if (i15 > 0) {
                        iMax = Math.min(i15, iMax);
                    }
                    czVar.resolve(iMax);
                }
                if (czVar.resolved) {
                    DependencyNode dependencyNode12 = (DependencyNode) this.start.g.get(0);
                    DependencyNode dependencyNode13 = (DependencyNode) this.end.g.get(0);
                    int i16 = dependencyNode12.value + this.start.c;
                    int i17 = dependencyNode13.value + this.end.c;
                    float horizontalBiasPercent = this.a.getHorizontalBiasPercent();
                    if (dependencyNode12 == dependencyNode13) {
                        i16 = dependencyNode12.value;
                        i17 = dependencyNode13.value;
                        horizontalBiasPercent = 0.5f;
                    }
                    this.start.resolve((int) ((((i17 - i16) - czVar.value) * horizontalBiasPercent) + i16 + 0.5f));
                    this.end.resolve(this.start.value + czVar.value);
                }
            }
        }
    }
}
