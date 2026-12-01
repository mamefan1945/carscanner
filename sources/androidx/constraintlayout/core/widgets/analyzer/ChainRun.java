package androidx.constraintlayout.core.widgets.analyzer;

import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.ConstraintWidgetContainer;
import defpackage.cz;
import defpackage.qf;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ChainRun extends WidgetRun {
    public final ArrayList e;
    public int f;

    public ChainRun(ConstraintWidget constraintWidget, int i) {
        ConstraintWidget constraintWidget2;
        super(constraintWidget);
        ArrayList arrayList = new ArrayList();
        this.e = arrayList;
        this.orientation = i;
        ConstraintWidget constraintWidget3 = this.a;
        ConstraintWidget previousChainMember = constraintWidget3.getPreviousChainMember(i);
        while (true) {
            constraintWidget2 = constraintWidget3;
            constraintWidget3 = previousChainMember;
            if (constraintWidget3 == null) {
                break;
            } else {
                previousChainMember = constraintWidget3.getPreviousChainMember(this.orientation);
            }
        }
        this.a = constraintWidget2;
        arrayList.add(constraintWidget2.getRun(this.orientation));
        ConstraintWidget nextChainMember = constraintWidget2.getNextChainMember(this.orientation);
        while (nextChainMember != null) {
            arrayList.add(nextChainMember.getRun(this.orientation));
            nextChainMember = nextChainMember.getNextChainMember(this.orientation);
        }
        int size = arrayList.size();
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList.get(i2);
            i2++;
            WidgetRun widgetRun = (WidgetRun) obj;
            int i3 = this.orientation;
            if (i3 == 0) {
                widgetRun.a.horizontalChainRun = this;
            } else if (i3 == 1) {
                widgetRun.a.verticalChainRun = this;
            }
        }
        if (this.orientation == 0 && ((ConstraintWidgetContainer) this.a.getParent()).isRtl() && arrayList.size() > 1) {
            this.a = ((WidgetRun) arrayList.get(arrayList.size() - 1)).a;
        }
        int i4 = this.orientation;
        ConstraintWidget constraintWidget4 = this.a;
        this.f = i4 == 0 ? constraintWidget4.getHorizontalChainStyle() : constraintWidget4.getVerticalChainStyle();
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final void a() {
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            ((WidgetRun) obj).a();
        }
        int size2 = arrayList.size();
        if (size2 < 1) {
            return;
        }
        ConstraintWidget constraintWidget = ((WidgetRun) arrayList.get(0)).a;
        ConstraintWidget constraintWidget2 = ((WidgetRun) arrayList.get(size2 - 1)).a;
        if (this.orientation == 0) {
            ConstraintAnchor constraintAnchor = constraintWidget.mLeft;
            ConstraintAnchor constraintAnchor2 = constraintWidget2.mRight;
            DependencyNode target = getTarget(constraintAnchor, 0);
            int margin = constraintAnchor.getMargin();
            ConstraintWidget constraintWidgetD = d();
            if (constraintWidgetD != null) {
                margin = constraintWidgetD.mLeft.getMargin();
            }
            if (target != null) {
                addTarget(this.start, target, margin);
            }
            DependencyNode target2 = getTarget(constraintAnchor2, 0);
            int margin2 = constraintAnchor2.getMargin();
            ConstraintWidget constraintWidgetE = e();
            if (constraintWidgetE != null) {
                margin2 = constraintWidgetE.mRight.getMargin();
            }
            if (target2 != null) {
                addTarget(this.end, target2, -margin2);
            }
        } else {
            ConstraintAnchor constraintAnchor3 = constraintWidget.mTop;
            ConstraintAnchor constraintAnchor4 = constraintWidget2.mBottom;
            DependencyNode target3 = getTarget(constraintAnchor3, 1);
            int margin3 = constraintAnchor3.getMargin();
            ConstraintWidget constraintWidgetD2 = d();
            if (constraintWidgetD2 != null) {
                margin3 = constraintWidgetD2.mTop.getMargin();
            }
            if (target3 != null) {
                addTarget(this.start, target3, margin3);
            }
            DependencyNode target4 = getTarget(constraintAnchor4, 1);
            int margin4 = constraintAnchor4.getMargin();
            ConstraintWidget constraintWidgetE2 = e();
            if (constraintWidgetE2 != null) {
                margin4 = constraintWidgetE2.mBottom.getMargin();
            }
            if (target4 != null) {
                addTarget(this.end, target4, -margin4);
            }
        }
        this.start.updateDelegate = this;
        this.end.updateDelegate = this;
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public void applyToWidget() {
        int i = 0;
        while (true) {
            ArrayList arrayList = this.e;
            if (i >= arrayList.size()) {
                return;
            }
            ((WidgetRun) arrayList.get(i)).applyToWidget();
            i++;
        }
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final void b() {
        this.b = null;
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            ((WidgetRun) obj).b();
        }
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final boolean c() {
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            if (!((WidgetRun) arrayList.get(i)).c()) {
                return false;
            }
        }
        return true;
    }

    public final ConstraintWidget d() {
        int i = 0;
        while (true) {
            ArrayList arrayList = this.e;
            if (i >= arrayList.size()) {
                return null;
            }
            WidgetRun widgetRun = (WidgetRun) arrayList.get(i);
            if (widgetRun.a.getVisibility() != 8) {
                return widgetRun.a;
            }
            i++;
        }
    }

    public final ConstraintWidget e() {
        ArrayList arrayList = this.e;
        for (int size = arrayList.size() - 1; size >= 0; size--) {
            WidgetRun widgetRun = (WidgetRun) arrayList.get(size);
            if (widgetRun.a.getVisibility() != 8) {
                return widgetRun.a;
            }
        }
        return null;
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final long getWrapDimension() {
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        long wrapDimension = 0;
        for (int i = 0; i < size; i++) {
            WidgetRun widgetRun = (WidgetRun) arrayList.get(i);
            wrapDimension = ((long) widgetRun.end.c) + widgetRun.getWrapDimension() + wrapDimension + ((long) widgetRun.start.c);
        }
        return wrapDimension;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("ChainRun ");
        sb.append(this.orientation == 0 ? "horizontal : " : "vertical : ");
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            sb.append("<");
            sb.append((WidgetRun) obj);
            sb.append("> ");
        }
        return sb.toString();
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun, androidx.constraintlayout.core.widgets.analyzer.Dependency
    public final void update(Dependency dependency) {
        int i;
        int i2;
        boolean z;
        float f;
        float f2;
        int i3;
        int i4;
        int i5;
        int i6;
        float f3;
        int i7;
        int i8;
        int i9;
        int i10;
        boolean z2;
        if (this.start.resolved && this.end.resolved) {
            ConstraintWidget parent = this.a.getParent();
            boolean zIsRtl = parent instanceof ConstraintWidgetContainer ? ((ConstraintWidgetContainer) parent).isRtl() : false;
            int i11 = this.end.value - this.start.value;
            ArrayList arrayList = this.e;
            int size = arrayList.size();
            int i12 = 0;
            while (true) {
                i = -1;
                i2 = 8;
                if (i12 >= size) {
                    i12 = -1;
                    break;
                } else if (((WidgetRun) arrayList.get(i12)).a.getVisibility() != 8) {
                    break;
                } else {
                    i12++;
                }
            }
            int i13 = size - 1;
            for (int i14 = i13; i14 >= 0; i14--) {
                if (((WidgetRun) arrayList.get(i14)).a.getVisibility() != 8) {
                    i = i14;
                    break;
                }
            }
            int i15 = 0;
            while (true) {
                if (i15 >= 2) {
                    z = zIsRtl;
                    f = qf.HUE_RED;
                    f2 = 0.0f;
                    i3 = 0;
                    i4 = 0;
                    i5 = 0;
                    break;
                }
                int i16 = 0;
                i5 = 0;
                int i17 = 0;
                int i18 = 0;
                f2 = qf.HUE_RED;
                while (i16 < size) {
                    WidgetRun widgetRun = (WidgetRun) arrayList.get(i16);
                    if (widgetRun.a.getVisibility() == i2) {
                        z2 = zIsRtl;
                    } else {
                        i18++;
                        if (i16 > 0 && i16 >= i12) {
                            i5 += widgetRun.start.c;
                        }
                        cz czVar = widgetRun.c;
                        int i19 = czVar.value;
                        boolean z3 = widgetRun.mDimensionBehavior != ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                        if (z3) {
                            int i20 = this.orientation;
                            if (i20 == 0 && !widgetRun.a.mHorizontalRun.c.resolved) {
                                return;
                            }
                            if (i20 == 1 && !widgetRun.a.mVerticalRun.c.resolved) {
                                return;
                            } else {
                                z2 = zIsRtl;
                            }
                        } else {
                            z2 = zIsRtl;
                            if (widgetRun.matchConstraintsType == 1 && i15 == 0) {
                                i19 = czVar.wrapValue;
                                i17++;
                            } else if (czVar.resolved) {
                            }
                            z3 = true;
                        }
                        if (z3) {
                            i5 += i19;
                        } else {
                            i17++;
                            float f4 = widgetRun.a.mWeight[this.orientation];
                            if (f4 >= qf.HUE_RED) {
                                f2 += f4;
                            }
                        }
                        if (i16 < i13 && i16 < i) {
                            i5 += -widgetRun.end.c;
                        }
                    }
                    i16++;
                    zIsRtl = z2;
                    i2 = 8;
                }
                z = zIsRtl;
                f = qf.HUE_RED;
                if (i5 < i11 || i17 == 0) {
                    i3 = i17;
                    i4 = i18;
                    break;
                } else {
                    i15++;
                    zIsRtl = z;
                    i2 = 8;
                }
            }
            int i21 = this.start.value;
            if (z) {
                i21 = this.end.value;
            }
            float f5 = 0.5f;
            if (i5 > i11) {
                i21 = z ? i21 + ((int) (((i5 - i11) / 2.0f) + 0.5f)) : i21 - ((int) (((i5 - i11) / 2.0f) + 0.5f));
            }
            if (i3 > 0) {
                float f6 = i11 - i5;
                int i22 = (int) ((f6 / i3) + 0.5f);
                int i23 = 0;
                int i24 = 0;
                while (i23 < size) {
                    float f7 = f5;
                    WidgetRun widgetRun2 = (WidgetRun) arrayList.get(i23);
                    int i25 = i3;
                    ConstraintWidget constraintWidget = widgetRun2.a;
                    cz czVar2 = widgetRun2.c;
                    int i26 = i21;
                    float f8 = f6;
                    if (constraintWidget.getVisibility() == 8 || widgetRun2.mDimensionBehavior != ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT || czVar2.resolved) {
                        i22 = i22;
                    } else {
                        int i27 = f2 > f ? (int) (((widgetRun2.a.mWeight[this.orientation] * f8) / f2) + f7) : i22;
                        int i28 = this.orientation;
                        ConstraintWidget constraintWidget2 = widgetRun2.a;
                        if (i28 == 0) {
                            i9 = constraintWidget2.mMatchConstraintMaxWidth;
                            i10 = constraintWidget2.mMatchConstraintMinWidth;
                        } else {
                            i9 = constraintWidget2.mMatchConstraintMaxHeight;
                            i10 = constraintWidget2.mMatchConstraintMinHeight;
                        }
                        int iMax = Math.max(i10, widgetRun2.matchConstraintsType == 1 ? Math.min(i27, czVar2.wrapValue) : i27);
                        if (i9 > 0) {
                            iMax = Math.min(i9, iMax);
                        }
                        if (iMax != i27) {
                            i24++;
                            i27 = iMax;
                        }
                        czVar2.resolve(i27);
                    }
                    i23++;
                    i3 = i25;
                    f5 = f7;
                    f6 = f8;
                    i21 = i26;
                    i22 = i22;
                }
                int i29 = i3;
                i6 = i21;
                f3 = f5;
                if (i24 > 0) {
                    i3 = i29 - i24;
                    i5 = 0;
                    for (int i30 = 0; i30 < size; i30++) {
                        WidgetRun widgetRun3 = (WidgetRun) arrayList.get(i30);
                        if (widgetRun3.a.getVisibility() != 8) {
                            if (i30 > 0 && i30 >= i12) {
                                i5 += widgetRun3.start.c;
                            }
                            i5 += widgetRun3.c.value;
                            if (i30 < i13 && i30 < i) {
                                i5 += -widgetRun3.end.c;
                            }
                        }
                    }
                } else {
                    i3 = i29;
                }
                i8 = 2;
                if (this.f == 2 && i24 == 0) {
                    i7 = 0;
                    this.f = 0;
                } else {
                    i7 = 0;
                }
            } else {
                i6 = i21;
                f3 = 0.5f;
                i7 = 0;
                i8 = 2;
            }
            if (i5 > i11) {
                this.f = i8;
            }
            if (i4 > 0 && i3 == 0 && i12 == i) {
                this.f = i8;
            }
            int i31 = this.f;
            if (i31 == 1) {
                int i32 = i4 > 1 ? (i11 - i5) / (i4 - 1) : i4 == 1 ? (i11 - i5) / 2 : i7;
                if (i3 > 0) {
                    i32 = i7;
                }
                int i33 = i6;
                for (int i34 = i7; i34 < size; i34++) {
                    WidgetRun widgetRun4 = (WidgetRun) arrayList.get(z ? size - (i34 + 1) : i34);
                    if (widgetRun4.a.getVisibility() == 8) {
                        widgetRun4.start.resolve(i33);
                        widgetRun4.end.resolve(i33);
                    } else {
                        if (i34 > 0) {
                            i33 = z ? i33 - i32 : i33 + i32;
                        }
                        if (i34 > 0 && i34 >= i12) {
                            DependencyNode dependencyNode = widgetRun4.start;
                            i33 = z ? i33 - dependencyNode.c : i33 + dependencyNode.c;
                        }
                        if (z) {
                            widgetRun4.end.resolve(i33);
                        } else {
                            widgetRun4.start.resolve(i33);
                        }
                        cz czVar3 = widgetRun4.c;
                        int i35 = czVar3.value;
                        if (widgetRun4.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT && widgetRun4.matchConstraintsType == 1) {
                            i35 = czVar3.wrapValue;
                        }
                        i33 = z ? i33 - i35 : i33 + i35;
                        if (z) {
                            widgetRun4.start.resolve(i33);
                        } else {
                            widgetRun4.end.resolve(i33);
                        }
                        widgetRun4.d = true;
                        if (i34 < i13 && i34 < i) {
                            DependencyNode dependencyNode2 = widgetRun4.end;
                            i33 = z ? i33 - (-dependencyNode2.c) : i33 + (-dependencyNode2.c);
                        }
                    }
                }
                return;
            }
            if (i31 == 0) {
                int i36 = (i11 - i5) / (i4 + 1);
                if (i3 > 0) {
                    i36 = i7;
                }
                int i37 = i6;
                for (int i38 = i7; i38 < size; i38++) {
                    WidgetRun widgetRun5 = (WidgetRun) arrayList.get(z ? size - (i38 + 1) : i38);
                    if (widgetRun5.a.getVisibility() == 8) {
                        widgetRun5.start.resolve(i37);
                        widgetRun5.end.resolve(i37);
                    } else {
                        int i39 = z ? i37 - i36 : i37 + i36;
                        if (i38 > 0 && i38 >= i12) {
                            DependencyNode dependencyNode3 = widgetRun5.start;
                            i39 = z ? i39 - dependencyNode3.c : i39 + dependencyNode3.c;
                        }
                        if (z) {
                            widgetRun5.end.resolve(i39);
                        } else {
                            widgetRun5.start.resolve(i39);
                        }
                        cz czVar4 = widgetRun5.c;
                        int iMin = czVar4.value;
                        if (widgetRun5.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT && widgetRun5.matchConstraintsType == 1) {
                            iMin = Math.min(iMin, czVar4.wrapValue);
                        }
                        i37 = z ? i39 - iMin : i39 + iMin;
                        if (z) {
                            widgetRun5.start.resolve(i37);
                        } else {
                            widgetRun5.end.resolve(i37);
                        }
                        if (i38 < i13 && i38 < i) {
                            DependencyNode dependencyNode4 = widgetRun5.end;
                            i37 = z ? i37 - (-dependencyNode4.c) : i37 + (-dependencyNode4.c);
                        }
                    }
                }
                return;
            }
            if (i31 == 2) {
                int i40 = this.orientation;
                ConstraintWidget constraintWidget3 = this.a;
                float horizontalBiasPercent = i40 == 0 ? constraintWidget3.getHorizontalBiasPercent() : constraintWidget3.getVerticalBiasPercent();
                if (z) {
                    horizontalBiasPercent = 1.0f - horizontalBiasPercent;
                }
                int i41 = (int) (((i11 - i5) * horizontalBiasPercent) + f3);
                if (i41 < 0 || i3 > 0) {
                    i41 = i7;
                }
                int i42 = z ? i6 - i41 : i6 + i41;
                for (int i43 = i7; i43 < size; i43++) {
                    WidgetRun widgetRun6 = (WidgetRun) arrayList.get(z ? size - (i43 + 1) : i43);
                    if (widgetRun6.a.getVisibility() == 8) {
                        widgetRun6.start.resolve(i42);
                        widgetRun6.end.resolve(i42);
                    } else {
                        if (i43 > 0 && i43 >= i12) {
                            DependencyNode dependencyNode5 = widgetRun6.start;
                            i42 = z ? i42 - dependencyNode5.c : i42 + dependencyNode5.c;
                        }
                        if (z) {
                            widgetRun6.end.resolve(i42);
                        } else {
                            widgetRun6.start.resolve(i42);
                        }
                        cz czVar5 = widgetRun6.c;
                        int i44 = czVar5.value;
                        if (widgetRun6.mDimensionBehavior == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT && widgetRun6.matchConstraintsType == 1) {
                            i44 = czVar5.wrapValue;
                        }
                        i42 = z ? i42 - i44 : i42 + i44;
                        if (z) {
                            widgetRun6.start.resolve(i42);
                        } else {
                            widgetRun6.end.resolve(i42);
                        }
                        if (i43 < i13 && i43 < i) {
                            DependencyNode dependencyNode6 = widgetRun6.end;
                            i42 = z ? i42 - (-dependencyNode6.c) : i42 + (-dependencyNode6.c);
                        }
                    }
                }
            }
        }
    }
}
