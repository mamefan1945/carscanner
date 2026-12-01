package androidx.constraintlayout.core.widgets.analyzer;

import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import defpackage.cz;
import defpackage.ie2;
import defpackage.vn1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class WidgetRun implements Dependency {
    public ConstraintWidget a;
    public vn1 b;
    protected ConstraintWidget.DimensionBehaviour mDimensionBehavior;
    public int matchConstraintsType;
    public final cz c = new cz(this);
    public int orientation = 0;
    public boolean d = false;
    public DependencyNode start = new DependencyNode(this);
    public DependencyNode end = new DependencyNode(this);
    protected RunType mRunType = RunType.NONE;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class RunType {
        public static final RunType CENTER;
        public static final RunType END;
        public static final RunType NONE;
        public static final RunType START;
        public static final /* synthetic */ RunType[] a;

        static {
            RunType runType = new RunType("NONE", 0);
            NONE = runType;
            RunType runType2 = new RunType("START", 1);
            START = runType2;
            RunType runType3 = new RunType("END", 2);
            END = runType3;
            RunType runType4 = new RunType("CENTER", 3);
            CENTER = runType4;
            a = new RunType[]{runType, runType2, runType3, runType4};
        }

        public static RunType valueOf(String str) {
            return (RunType) Enum.valueOf(RunType.class, str);
        }

        public static RunType[] values() {
            return (RunType[]) a.clone();
        }
    }

    public WidgetRun(ConstraintWidget constraintWidget) {
        this.a = constraintWidget;
    }

    public abstract void a();

    public final void addTarget(DependencyNode dependencyNode, DependencyNode dependencyNode2, int i, cz czVar) {
        dependencyNode.g.add(dependencyNode2);
        dependencyNode.g.add(this.c);
        dependencyNode.d = i;
        dependencyNode.e = czVar;
        dependencyNode2.f.add(dependencyNode);
        czVar.f.add(dependencyNode);
    }

    public abstract void applyToWidget();

    public abstract void b();

    public abstract boolean c();

    public final int getLimitedDimension(int i, int i2) {
        ConstraintWidget constraintWidget = this.a;
        if (i2 == 0) {
            int i3 = constraintWidget.mMatchConstraintMaxWidth;
            int iMax = Math.max(constraintWidget.mMatchConstraintMinWidth, i);
            if (i3 > 0) {
                iMax = Math.min(i3, i);
            }
            if (iMax != i) {
                return iMax;
            }
        } else {
            int i4 = constraintWidget.mMatchConstraintMaxHeight;
            int iMax2 = Math.max(constraintWidget.mMatchConstraintMinHeight, i);
            if (i4 > 0) {
                iMax2 = Math.min(i4, i);
            }
            if (iMax2 != i) {
                return iMax2;
            }
        }
        return i;
    }

    public final DependencyNode getTarget(ConstraintAnchor constraintAnchor) {
        ConstraintAnchor constraintAnchor2 = constraintAnchor.mTarget;
        if (constraintAnchor2 == null) {
            return null;
        }
        ConstraintWidget constraintWidget = constraintAnchor2.mOwner;
        int i = ie2.a[constraintAnchor2.mType.ordinal()];
        if (i == 1) {
            return constraintWidget.mHorizontalRun.start;
        }
        if (i == 2) {
            return constraintWidget.mHorizontalRun.end;
        }
        if (i == 3) {
            return constraintWidget.mVerticalRun.start;
        }
        if (i == 4) {
            return constraintWidget.mVerticalRun.baseline;
        }
        if (i != 5) {
            return null;
        }
        return constraintWidget.mVerticalRun.end;
    }

    public long getWrapDimension() {
        cz czVar = this.c;
        if (czVar.resolved) {
            return czVar.value;
        }
        return 0L;
    }

    public boolean isCenterConnection() {
        int size = this.start.g.size();
        int i = 0;
        for (int i2 = 0; i2 < size; i2++) {
            if (((DependencyNode) this.start.g.get(i2)).a != this) {
                i++;
            }
        }
        int size2 = this.end.g.size();
        for (int i3 = 0; i3 < size2; i3++) {
            if (((DependencyNode) this.end.g.get(i3)).a != this) {
                i++;
            }
        }
        return i >= 2;
    }

    public boolean isDimensionResolved() {
        return this.c.resolved;
    }

    public boolean isResolved() {
        return this.d;
    }

    /* JADX WARN: Code duplicated, block: B:29:0x0056 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:30:0x0058  */
    /* JADX WARN: Code duplicated, block: B:33:0x0060  */
    /* JADX WARN: Code duplicated, block: B:35:0x0068  */
    /* JADX WARN: Code duplicated, block: B:36:0x006f  */
    public void updateRunCenter(Dependency dependency, ConstraintAnchor constraintAnchor, ConstraintAnchor constraintAnchor2, int i) {
        float dimensionRatio;
        cz czVar;
        int i2;
        DependencyNode target = getTarget(constraintAnchor);
        DependencyNode target2 = getTarget(constraintAnchor2);
        if (target.resolved && target2.resolved) {
            int margin = constraintAnchor.getMargin() + target.value;
            int margin2 = target2.value - constraintAnchor2.getMargin();
            int i3 = margin2 - margin;
            cz czVar2 = this.c;
            if (!czVar2.resolved) {
                ConstraintWidget.DimensionBehaviour dimensionBehaviour = this.mDimensionBehavior;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                if (dimensionBehaviour == dimensionBehaviour2) {
                    int i4 = this.matchConstraintsType;
                    if (i4 == 0) {
                        czVar2.resolve(getLimitedDimension(i3, i));
                    } else if (i4 == 1) {
                        czVar2.resolve(Math.min(getLimitedDimension(czVar2.wrapValue, i), i3));
                    } else if (i4 == 2) {
                        ConstraintWidget parent = this.a.getParent();
                        if (parent != null) {
                            cz czVar3 = (i == 0 ? parent.mHorizontalRun : parent.mVerticalRun).c;
                            if (czVar3.resolved) {
                                ConstraintWidget constraintWidget = this.a;
                                czVar2.resolve(getLimitedDimension((int) ((czVar3.value * (i == 0 ? constraintWidget.mMatchConstraintPercentWidth : constraintWidget.mMatchConstraintPercentHeight)) + 0.5f), i));
                            }
                        }
                    } else if (i4 == 3) {
                        ConstraintWidget constraintWidget2 = this.a;
                        WidgetRun widgetRun = constraintWidget2.mHorizontalRun;
                        if (widgetRun.mDimensionBehavior == dimensionBehaviour2 && widgetRun.matchConstraintsType == 3) {
                            VerticalWidgetRun verticalWidgetRun = constraintWidget2.mVerticalRun;
                            if (verticalWidgetRun.mDimensionBehavior != dimensionBehaviour2 || verticalWidgetRun.matchConstraintsType != 3) {
                                if (i == 0) {
                                    widgetRun = constraintWidget2.mVerticalRun;
                                }
                                if (widgetRun.c.resolved) {
                                    dimensionRatio = constraintWidget2.getDimensionRatio();
                                    czVar = widgetRun.c;
                                    if (i == 1) {
                                        i2 = (int) ((czVar.value / dimensionRatio) + 0.5f);
                                    } else {
                                        i2 = (int) ((dimensionRatio * czVar.value) + 0.5f);
                                    }
                                    czVar2.resolve(i2);
                                }
                            }
                        } else {
                            if (i == 0) {
                                widgetRun = constraintWidget2.mVerticalRun;
                            }
                            if (widgetRun.c.resolved) {
                                dimensionRatio = constraintWidget2.getDimensionRatio();
                                czVar = widgetRun.c;
                                if (i == 1) {
                                    i2 = (int) ((czVar.value / dimensionRatio) + 0.5f);
                                } else {
                                    i2 = (int) ((dimensionRatio * czVar.value) + 0.5f);
                                }
                                czVar2.resolve(i2);
                            }
                        }
                    }
                }
            }
            if (czVar2.resolved) {
                if (czVar2.value == i3) {
                    this.start.resolve(margin);
                    this.end.resolve(margin2);
                    return;
                }
                ConstraintWidget constraintWidget3 = this.a;
                float horizontalBiasPercent = i == 0 ? constraintWidget3.getHorizontalBiasPercent() : constraintWidget3.getVerticalBiasPercent();
                if (target == target2) {
                    margin = target.value;
                    margin2 = target2.value;
                    horizontalBiasPercent = 0.5f;
                }
                this.start.resolve((int) ((((margin2 - margin) - czVar2.value) * horizontalBiasPercent) + margin + 0.5f));
                this.end.resolve(this.start.value + czVar2.value);
            }
        }
    }

    public long wrapSize(int i) {
        cz czVar = this.c;
        if (!czVar.resolved) {
            return 0L;
        }
        long j = czVar.value;
        if (isCenterConnection()) {
            return j + ((long) (this.start.c - this.end.c));
        }
        return i == 0 ? j + ((long) this.start.c) : j - ((long) this.end.c);
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.Dependency
    public void update(Dependency dependency) {
    }

    public void updateRunEnd(Dependency dependency) {
    }

    public void updateRunStart(Dependency dependency) {
    }

    public final void addTarget(DependencyNode dependencyNode, DependencyNode dependencyNode2, int i) {
        dependencyNode.g.add(dependencyNode2);
        dependencyNode.c = i;
        dependencyNode2.f.add(dependencyNode);
    }

    public final DependencyNode getTarget(ConstraintAnchor constraintAnchor, int i) {
        ConstraintAnchor constraintAnchor2 = constraintAnchor.mTarget;
        if (constraintAnchor2 == null) {
            return null;
        }
        ConstraintWidget constraintWidget = constraintAnchor2.mOwner;
        WidgetRun widgetRun = i == 0 ? constraintWidget.mHorizontalRun : constraintWidget.mVerticalRun;
        int i2 = ie2.a[constraintAnchor2.mType.ordinal()];
        if (i2 != 1) {
            if (i2 != 2) {
                if (i2 != 3) {
                    if (i2 != 5) {
                        return null;
                    }
                }
            }
            return widgetRun.end;
        }
        return widgetRun.start;
    }
}
