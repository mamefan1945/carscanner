package androidx.constraintlayout.core.widgets.analyzer;

import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.Helper;
import defpackage.cz;
import defpackage.hy;
import defpackage.lf;
import defpackage.qf;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class VerticalWidgetRun extends WidgetRun {
    public DependencyNode baseline;
    public lf e;

    public VerticalWidgetRun(ConstraintWidget constraintWidget) {
        super(constraintWidget);
        DependencyNode dependencyNode = new DependencyNode(this);
        this.baseline = dependencyNode;
        this.e = null;
        this.start.b = hy.TOP;
        this.end.b = hy.BOTTOM;
        dependencyNode.b = hy.BASELINE;
        this.orientation = 1;
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final void a() {
        ConstraintWidget parent;
        ConstraintWidget parent2;
        ConstraintWidget constraintWidget = this.a;
        boolean z = constraintWidget.measured;
        cz czVar = this.c;
        if (z) {
            czVar.resolve(constraintWidget.getHeight());
        }
        boolean z2 = czVar.resolved;
        ArrayList arrayList = czVar.f;
        ArrayList arrayList2 = czVar.g;
        if (!z2) {
            this.mDimensionBehavior = this.a.getVerticalDimensionBehaviour();
            if (this.a.hasBaseline()) {
                this.e = new lf(this);
            }
            ConstraintWidget.DimensionBehaviour dimensionBehaviour = this.mDimensionBehavior;
            if (dimensionBehaviour != ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                if (dimensionBehaviour == ConstraintWidget.DimensionBehaviour.MATCH_PARENT && (parent2 = this.a.getParent()) != null && parent2.getVerticalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.FIXED) {
                    int height = (parent2.getHeight() - this.a.mTop.getMargin()) - this.a.mBottom.getMargin();
                    addTarget(this.start, parent2.mVerticalRun.start, this.a.mTop.getMargin());
                    addTarget(this.end, parent2.mVerticalRun.end, -this.a.mBottom.getMargin());
                    czVar.resolve(height);
                    return;
                }
                if (this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.FIXED) {
                    czVar.resolve(this.a.getHeight());
                }
            }
        } else if (this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_PARENT && (parent = this.a.getParent()) != null && parent.getVerticalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.FIXED) {
            addTarget(this.start, parent.mVerticalRun.start, this.a.mTop.getMargin());
            addTarget(this.end, parent.mVerticalRun.end, -this.a.mBottom.getMargin());
            return;
        }
        boolean z3 = czVar.resolved;
        if (z3) {
            ConstraintWidget constraintWidget2 = this.a;
            if (constraintWidget2.measured) {
                ConstraintAnchor[] constraintAnchorArr = constraintWidget2.mListAnchors;
                ConstraintAnchor constraintAnchor = constraintAnchorArr[2];
                ConstraintAnchor constraintAnchor2 = constraintAnchor.mTarget;
                if (constraintAnchor2 != null && constraintAnchorArr[3].mTarget != null) {
                    if (constraintWidget2.isInVerticalChain()) {
                        this.start.c = this.a.mListAnchors[2].getMargin();
                        this.end.c = -this.a.mListAnchors[3].getMargin();
                    } else {
                        DependencyNode target = getTarget(this.a.mListAnchors[2]);
                        if (target != null) {
                            addTarget(this.start, target, this.a.mListAnchors[2].getMargin());
                        }
                        DependencyNode target2 = getTarget(this.a.mListAnchors[3]);
                        if (target2 != null) {
                            addTarget(this.end, target2, -this.a.mListAnchors[3].getMargin());
                        }
                        this.start.delegateToWidgetRun = true;
                        this.end.delegateToWidgetRun = true;
                    }
                    if (this.a.hasBaseline()) {
                        addTarget(this.baseline, this.start, this.a.getBaselineDistance());
                        return;
                    }
                    return;
                }
                if (constraintAnchor2 != null) {
                    DependencyNode target3 = getTarget(constraintAnchor);
                    if (target3 != null) {
                        addTarget(this.start, target3, this.a.mListAnchors[2].getMargin());
                        addTarget(this.end, this.start, czVar.value);
                        if (this.a.hasBaseline()) {
                            addTarget(this.baseline, this.start, this.a.getBaselineDistance());
                            return;
                        }
                        return;
                    }
                    return;
                }
                ConstraintAnchor constraintAnchor3 = constraintAnchorArr[3];
                if (constraintAnchor3.mTarget != null) {
                    DependencyNode target4 = getTarget(constraintAnchor3);
                    if (target4 != null) {
                        addTarget(this.end, target4, -this.a.mListAnchors[3].getMargin());
                        addTarget(this.start, this.end, -czVar.value);
                    }
                    if (this.a.hasBaseline()) {
                        addTarget(this.baseline, this.start, this.a.getBaselineDistance());
                        return;
                    }
                    return;
                }
                ConstraintAnchor constraintAnchor4 = constraintAnchorArr[4];
                if (constraintAnchor4.mTarget != null) {
                    DependencyNode target5 = getTarget(constraintAnchor4);
                    if (target5 != null) {
                        addTarget(this.baseline, target5, 0);
                        addTarget(this.start, this.baseline, -this.a.getBaselineDistance());
                        addTarget(this.end, this.start, czVar.value);
                        return;
                    }
                    return;
                }
                if ((constraintWidget2 instanceof Helper) || constraintWidget2.getParent() == null || this.a.getAnchor(ConstraintAnchor.Type.CENTER).mTarget != null) {
                    return;
                }
                addTarget(this.start, this.a.getParent().mVerticalRun.start, this.a.getY());
                addTarget(this.end, this.start, czVar.value);
                if (this.a.hasBaseline()) {
                    addTarget(this.baseline, this.start, this.a.getBaselineDistance());
                    return;
                }
                return;
            }
        }
        if (z3 || this.mDimensionBehavior != ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
            czVar.addDependency(this);
        } else {
            ConstraintWidget constraintWidget3 = this.a;
            int i = constraintWidget3.mMatchConstraintDefaultHeight;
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
            } else if (i == 3 && !constraintWidget3.isInVerticalChain()) {
                ConstraintWidget constraintWidget4 = this.a;
                if (constraintWidget4.mMatchConstraintDefaultWidth != 3) {
                    cz czVar3 = constraintWidget4.mHorizontalRun.c;
                    arrayList2.add(czVar3);
                    czVar3.f.add(czVar);
                    czVar.delegateToWidgetRun = true;
                    arrayList.add(this.start);
                    arrayList.add(this.end);
                }
            }
        }
        ConstraintWidget constraintWidget5 = this.a;
        ConstraintAnchor[] constraintAnchorArr2 = constraintWidget5.mListAnchors;
        ConstraintAnchor constraintAnchor5 = constraintAnchorArr2[2];
        ConstraintAnchor constraintAnchor6 = constraintAnchor5.mTarget;
        if (constraintAnchor6 != null && constraintAnchorArr2[3].mTarget != null) {
            if (constraintWidget5.isInVerticalChain()) {
                this.start.c = this.a.mListAnchors[2].getMargin();
                this.end.c = -this.a.mListAnchors[3].getMargin();
            } else {
                DependencyNode target6 = getTarget(this.a.mListAnchors[2]);
                DependencyNode target7 = getTarget(this.a.mListAnchors[3]);
                if (target6 != null) {
                    target6.addDependency(this);
                }
                if (target7 != null) {
                    target7.addDependency(this);
                }
                this.mRunType = WidgetRun.RunType.CENTER;
            }
            if (this.a.hasBaseline()) {
                addTarget(this.baseline, this.start, 1, this.e);
            }
        } else if (constraintAnchor6 != null) {
            DependencyNode target8 = getTarget(constraintAnchor5);
            if (target8 != null) {
                addTarget(this.start, target8, this.a.mListAnchors[2].getMargin());
                addTarget(this.end, this.start, 1, czVar);
                if (this.a.hasBaseline()) {
                    addTarget(this.baseline, this.start, 1, this.e);
                }
                ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = this.mDimensionBehavior;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                if (dimensionBehaviour2 == dimensionBehaviour3 && this.a.getDimensionRatio() > qf.HUE_RED) {
                    HorizontalWidgetRun horizontalWidgetRun = this.a.mHorizontalRun;
                    if (horizontalWidgetRun.mDimensionBehavior == dimensionBehaviour3) {
                        horizontalWidgetRun.c.f.add(czVar);
                        arrayList2.add(this.a.mHorizontalRun.c);
                        czVar.updateDelegate = this;
                    }
                }
            }
        } else {
            ConstraintAnchor constraintAnchor7 = constraintAnchorArr2[3];
            if (constraintAnchor7.mTarget != null) {
                DependencyNode target9 = getTarget(constraintAnchor7);
                if (target9 != null) {
                    addTarget(this.end, target9, -this.a.mListAnchors[3].getMargin());
                    addTarget(this.start, this.end, -1, czVar);
                    if (this.a.hasBaseline()) {
                        addTarget(this.baseline, this.start, 1, this.e);
                    }
                }
            } else {
                ConstraintAnchor constraintAnchor8 = constraintAnchorArr2[4];
                if (constraintAnchor8.mTarget != null) {
                    DependencyNode target10 = getTarget(constraintAnchor8);
                    if (target10 != null) {
                        addTarget(this.baseline, target10, 0);
                        addTarget(this.start, this.baseline, -1, this.e);
                        addTarget(this.end, this.start, 1, czVar);
                    }
                } else if (!(constraintWidget5 instanceof Helper) && constraintWidget5.getParent() != null) {
                    addTarget(this.start, this.a.getParent().mVerticalRun.start, this.a.getY());
                    addTarget(this.end, this.start, 1, czVar);
                    if (this.a.hasBaseline()) {
                        addTarget(this.baseline, this.start, 1, this.e);
                    }
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour4 = this.mDimensionBehavior;
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour5 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                    if (dimensionBehaviour4 == dimensionBehaviour5 && this.a.getDimensionRatio() > qf.HUE_RED) {
                        HorizontalWidgetRun horizontalWidgetRun2 = this.a.mHorizontalRun;
                        if (horizontalWidgetRun2.mDimensionBehavior == dimensionBehaviour5) {
                            horizontalWidgetRun2.c.f.add(czVar);
                            arrayList2.add(this.a.mHorizontalRun.c);
                            czVar.updateDelegate = this;
                        }
                    }
                }
            }
        }
        if (arrayList2.size() == 0) {
            czVar.readyToSolve = true;
        }
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public void applyToWidget() {
        DependencyNode dependencyNode = this.start;
        if (dependencyNode.resolved) {
            this.a.setY(dependencyNode.value);
        }
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final void b() {
        this.b = null;
        this.start.clear();
        this.end.clear();
        this.baseline.clear();
        this.c.clear();
        this.d = false;
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final boolean c() {
        return this.mDimensionBehavior != ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT || this.a.mMatchConstraintDefaultHeight == 0;
    }

    public final void d() {
        this.d = false;
        this.start.clear();
        this.start.resolved = false;
        this.end.clear();
        this.end.resolved = false;
        this.baseline.clear();
        this.baseline.resolved = false;
        this.c.resolved = false;
    }

    public final String toString() {
        return "VerticalRun " + this.a.getDebugName();
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun, androidx.constraintlayout.core.widgets.analyzer.Dependency
    public final void update(Dependency dependency) {
        float f;
        float dimensionRatio;
        int dimensionRatio2;
        int i = b.a[this.mRunType.ordinal()];
        if (i == 1) {
            updateRunStart(dependency);
        } else if (i == 2) {
            updateRunEnd(dependency);
        } else if (i == 3) {
            ConstraintWidget constraintWidget = this.a;
            updateRunCenter(dependency, constraintWidget.mTop, constraintWidget.mBottom, 1);
            return;
        }
        cz czVar = this.c;
        if (czVar.readyToSolve && !czVar.resolved && this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
            ConstraintWidget constraintWidget2 = this.a;
            int i2 = constraintWidget2.mMatchConstraintDefaultHeight;
            if (i2 == 2) {
                ConstraintWidget parent = constraintWidget2.getParent();
                if (parent != null) {
                    cz czVar2 = parent.mVerticalRun.c;
                    if (czVar2.resolved) {
                        czVar.resolve((int) ((czVar2.value * this.a.mMatchConstraintPercentHeight) + 0.5f));
                    }
                }
            } else if (i2 == 3 && constraintWidget2.mHorizontalRun.c.resolved) {
                int dimensionRatioSide = constraintWidget2.getDimensionRatioSide();
                if (dimensionRatioSide != -1) {
                    if (dimensionRatioSide == 0) {
                        ConstraintWidget constraintWidget3 = this.a;
                        dimensionRatio2 = (int) ((constraintWidget3.getDimensionRatio() * constraintWidget3.mHorizontalRun.c.value) + 0.5f);
                    } else if (dimensionRatioSide != 1) {
                        dimensionRatio2 = 0;
                    } else {
                        ConstraintWidget constraintWidget4 = this.a;
                        f = constraintWidget4.mHorizontalRun.c.value;
                        dimensionRatio = constraintWidget4.getDimensionRatio();
                    }
                    czVar.resolve(dimensionRatio2);
                } else {
                    ConstraintWidget constraintWidget5 = this.a;
                    f = constraintWidget5.mHorizontalRun.c.value;
                    dimensionRatio = constraintWidget5.getDimensionRatio();
                }
                dimensionRatio2 = (int) ((f / dimensionRatio) + 0.5f);
                czVar.resolve(dimensionRatio2);
            }
        }
        DependencyNode dependencyNode = this.start;
        if (dependencyNode.readyToSolve) {
            DependencyNode dependencyNode2 = this.end;
            if (dependencyNode2.readyToSolve) {
                if (dependencyNode.resolved && dependencyNode2.resolved && czVar.resolved) {
                    return;
                }
                if (!czVar.resolved && this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                    ConstraintWidget constraintWidget6 = this.a;
                    if (constraintWidget6.mMatchConstraintDefaultWidth == 0 && !constraintWidget6.isInVerticalChain()) {
                        DependencyNode dependencyNode3 = (DependencyNode) this.start.g.get(0);
                        DependencyNode dependencyNode4 = (DependencyNode) this.end.g.get(0);
                        int i3 = dependencyNode3.value;
                        DependencyNode dependencyNode5 = this.start;
                        int i4 = i3 + dependencyNode5.c;
                        int i5 = dependencyNode4.value + this.end.c;
                        dependencyNode5.resolve(i4);
                        this.end.resolve(i5);
                        czVar.resolve(i5 - i4);
                        return;
                    }
                }
                if (!czVar.resolved && this.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT && this.matchConstraintsType == 1 && this.start.g.size() > 0 && this.end.g.size() > 0) {
                    DependencyNode dependencyNode6 = (DependencyNode) this.start.g.get(0);
                    int i6 = (((DependencyNode) this.end.g.get(0)).value + this.end.c) - (dependencyNode6.value + this.start.c);
                    int i7 = czVar.wrapValue;
                    if (i6 < i7) {
                        czVar.resolve(i6);
                    } else {
                        czVar.resolve(i7);
                    }
                }
                if (czVar.resolved && this.start.g.size() > 0 && this.end.g.size() > 0) {
                    DependencyNode dependencyNode7 = (DependencyNode) this.start.g.get(0);
                    DependencyNode dependencyNode8 = (DependencyNode) this.end.g.get(0);
                    int i8 = dependencyNode7.value + this.start.c;
                    int i9 = dependencyNode8.value + this.end.c;
                    float verticalBiasPercent = this.a.getVerticalBiasPercent();
                    if (dependencyNode7 == dependencyNode8) {
                        i8 = dependencyNode7.value;
                        i9 = dependencyNode8.value;
                        verticalBiasPercent = 0.5f;
                    }
                    this.start.resolve((int) ((((i9 - i8) - czVar.value) * verticalBiasPercent) + i8 + 0.5f));
                    this.end.resolve(this.start.value + czVar.value);
                }
            }
        }
    }
}
