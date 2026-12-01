package defpackage;

import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.Guideline;
import androidx.constraintlayout.core.widgets.analyzer.Dependency;
import androidx.constraintlayout.core.widgets.analyzer.DependencyNode;
import androidx.constraintlayout.core.widgets.analyzer.WidgetRun;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lh0 extends WidgetRun {
    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final void a() {
        Guideline guideline = (Guideline) this.a;
        int relativeBegin = guideline.getRelativeBegin();
        int relativeEnd = guideline.getRelativeEnd();
        guideline.getRelativePercent();
        if (guideline.getOrientation() == 1) {
            DependencyNode dependencyNode = this.start;
            if (relativeBegin != -1) {
                dependencyNode.g.add(this.a.mParent.mHorizontalRun.start);
                this.a.mParent.mHorizontalRun.start.f.add(this.start);
                this.start.c = relativeBegin;
            } else if (relativeEnd != -1) {
                dependencyNode.g.add(this.a.mParent.mHorizontalRun.end);
                this.a.mParent.mHorizontalRun.end.f.add(this.start);
                this.start.c = -relativeEnd;
            } else {
                dependencyNode.delegateToWidgetRun = true;
                dependencyNode.g.add(this.a.mParent.mHorizontalRun.end);
                this.a.mParent.mHorizontalRun.end.f.add(this.start);
            }
            d(this.a.mHorizontalRun.start);
            d(this.a.mHorizontalRun.end);
            return;
        }
        DependencyNode dependencyNode2 = this.start;
        if (relativeBegin != -1) {
            dependencyNode2.g.add(this.a.mParent.mVerticalRun.start);
            this.a.mParent.mVerticalRun.start.f.add(this.start);
            this.start.c = relativeBegin;
        } else if (relativeEnd != -1) {
            dependencyNode2.g.add(this.a.mParent.mVerticalRun.end);
            this.a.mParent.mVerticalRun.end.f.add(this.start);
            this.start.c = -relativeEnd;
        } else {
            dependencyNode2.delegateToWidgetRun = true;
            dependencyNode2.g.add(this.a.mParent.mVerticalRun.end);
            this.a.mParent.mVerticalRun.end.f.add(this.start);
        }
        d(this.a.mVerticalRun.start);
        d(this.a.mVerticalRun.end);
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final void applyToWidget() {
        int orientation = ((Guideline) this.a).getOrientation();
        ConstraintWidget constraintWidget = this.a;
        if (orientation == 1) {
            constraintWidget.setX(this.start.value);
        } else {
            constraintWidget.setY(this.start.value);
        }
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final void b() {
        this.start.clear();
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun
    public final boolean c() {
        return false;
    }

    public final void d(DependencyNode dependencyNode) {
        this.start.f.add(dependencyNode);
        dependencyNode.g.add(this.start);
    }

    @Override // androidx.constraintlayout.core.widgets.analyzer.WidgetRun, androidx.constraintlayout.core.widgets.analyzer.Dependency
    public final void update(Dependency dependency) {
        DependencyNode dependencyNode = this.start;
        if (dependencyNode.readyToSolve && !dependencyNode.resolved) {
            DependencyNode dependencyNode2 = (DependencyNode) dependencyNode.g.get(0);
            this.start.resolve((int) ((((Guideline) this.a).getRelativePercent() * dependencyNode2.value) + 0.5f));
        }
    }
}
