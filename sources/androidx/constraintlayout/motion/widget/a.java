package androidx.constraintlayout.motion.widget;

import android.graphics.Rect;
import android.util.Log;
import android.util.SparseArray;
import android.view.View;
import android.view.ViewGroup;
import androidx.constraintlayout.core.widgets.Barrier;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.ConstraintWidgetContainer;
import androidx.constraintlayout.core.widgets.Flow;
import androidx.constraintlayout.core.widgets.Guideline;
import androidx.constraintlayout.core.widgets.Helper;
import androidx.constraintlayout.core.widgets.HelperWidget;
import androidx.constraintlayout.core.widgets.Placeholder;
import androidx.constraintlayout.core.widgets.VirtualLayout;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.constraintlayout.motion.utils.ViewState;
import androidx.constraintlayout.widget.ConstraintHelper;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.constraintlayout.widget.ConstraintSet;
import androidx.constraintlayout.widget.Constraints;
import defpackage.w11;
import java.util.ArrayList;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a {
    public ConstraintWidgetContainer a = new ConstraintWidgetContainer();
    public ConstraintWidgetContainer b = new ConstraintWidgetContainer();
    public ConstraintSet c = null;
    public ConstraintSet d = null;
    public int e;
    public int f;
    public final /* synthetic */ MotionLayout g;

    public a(MotionLayout motionLayout) {
        this.g = motionLayout;
    }

    public static void c(ConstraintWidgetContainer constraintWidgetContainer, ConstraintWidgetContainer constraintWidgetContainer2) {
        ConstraintWidget helperWidget;
        ArrayList<ConstraintWidget> children = constraintWidgetContainer.getChildren();
        HashMap<ConstraintWidget, ConstraintWidget> map = new HashMap<>();
        map.put(constraintWidgetContainer, constraintWidgetContainer2);
        constraintWidgetContainer2.getChildren().clear();
        constraintWidgetContainer2.copy(constraintWidgetContainer, map);
        int size = children.size();
        int i = 0;
        int i2 = 0;
        while (i2 < size) {
            ConstraintWidget constraintWidget = children.get(i2);
            i2++;
            ConstraintWidget constraintWidget2 = constraintWidget;
            if (constraintWidget2 instanceof Barrier) {
                helperWidget = new Barrier();
            } else if (constraintWidget2 instanceof Guideline) {
                helperWidget = new Guideline();
            } else if (constraintWidget2 instanceof Flow) {
                helperWidget = new Flow();
            } else if (constraintWidget2 instanceof Placeholder) {
                helperWidget = new Placeholder();
            } else {
                helperWidget = constraintWidget2 instanceof Helper ? new HelperWidget() : new ConstraintWidget();
            }
            constraintWidgetContainer2.add(helperWidget);
            map.put(constraintWidget2, helperWidget);
        }
        int size2 = children.size();
        while (i < size2) {
            ConstraintWidget constraintWidget3 = children.get(i);
            i++;
            ConstraintWidget constraintWidget4 = constraintWidget3;
            map.get(constraintWidget4).copy(constraintWidget4, map);
        }
    }

    public static ConstraintWidget d(ConstraintWidgetContainer constraintWidgetContainer, View view) {
        if (constraintWidgetContainer.getCompanionWidget() == view) {
            return constraintWidgetContainer;
        }
        ArrayList<ConstraintWidget> children = constraintWidgetContainer.getChildren();
        int size = children.size();
        for (int i = 0; i < size; i++) {
            ConstraintWidget constraintWidget = children.get(i);
            if (constraintWidget.getCompanionWidget() == view) {
                return constraintWidget;
            }
        }
        return null;
    }

    /* JADX WARN: Code duplicated, block: B:24:0x00cb  */
    /* JADX WARN: Code duplicated, block: B:26:0x00d3  */
    /* JADX WARN: Code duplicated, block: B:28:0x00e7  */
    /* JADX WARN: Code duplicated, block: B:29:0x00eb  */
    /* JADX WARN: Code duplicated, block: B:31:0x0119  */
    /* JADX WARN: Code duplicated, block: B:33:0x011d  */
    /* JADX WARN: Code duplicated, block: B:46:0x014b A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:48:0x014b A[SYNTHETIC] */
    /* JADX WARN: Instruction removed from duplicated block: B:33:0x011d, please report this as an issue */
    public final void a() {
        HashMap map;
        int[] iArr;
        ConstraintWidget constraintWidgetD;
        Rect rectQ;
        int width;
        int height;
        int i;
        MotionLayout motionLayout = this.g;
        int childCount = motionLayout.getChildCount();
        HashMap map2 = motionLayout.B;
        map2.clear();
        SparseArray sparseArray = new SparseArray();
        int[] iArr2 = new int[childCount];
        for (int i2 = 0; i2 < childCount; i2++) {
            View childAt = motionLayout.getChildAt(i2);
            MotionController motionController = new MotionController(childAt);
            int id = childAt.getId();
            iArr2[i2] = id;
            sparseArray.put(id, motionController);
            map2.put(childAt, motionController);
        }
        int i3 = 0;
        while (i3 < childCount) {
            View childAt2 = motionLayout.getChildAt(i3);
            MotionController motionController2 = (MotionController) map2.get(childAt2);
            if (motionController2 == null) {
                map = map2;
                iArr = iArr2;
            } else {
                Rect rect = motionController2.a;
                if (this.c != null) {
                    ConstraintWidget constraintWidgetD2 = d(this.a, childAt2);
                    if (constraintWidgetD2 != null) {
                        map = map2;
                        iArr = iArr2;
                        motionController2.setStartState(motionLayout.q(constraintWidgetD2), this.c, motionLayout.getWidth(), motionLayout.getHeight());
                    } else {
                        map = map2;
                        iArr = iArr2;
                        if (motionLayout.L != 0) {
                            Log.e("MotionLayout", Debug.getLocation() + "no widget for  " + Debug.getName(childAt2) + " (" + childAt2.getClass().getName() + ")");
                        }
                    }
                } else {
                    map = map2;
                    iArr = iArr2;
                    if (motionLayout.y0) {
                        motionController2.setStartState((ViewState) motionLayout.A0.get(childAt2), childAt2, motionLayout.z0, motionLayout.B0, motionLayout.C0);
                    }
                    if (this.d == null) {
                        constraintWidgetD = d(this.b, childAt2);
                        if (constraintWidgetD != null) {
                            rectQ = motionLayout.q(constraintWidgetD);
                            ConstraintSet constraintSet = this.d;
                            width = motionLayout.getWidth();
                            height = motionLayout.getHeight();
                            w11 w11Var = motionController2.g;
                            i = constraintSet.mRotate;
                            if (i != 0) {
                                MotionController.h(rectQ, rect, i, width, height);
                            } else {
                                rect = rectQ;
                            }
                            w11Var.c = 1.0f;
                            w11Var.d = 1.0f;
                            motionController2.g(w11Var);
                            w11Var.i(rect.left, rect.top, rect.width(), rect.height());
                            w11Var.b(constraintSet.getParameters(motionController2.c));
                            motionController2.i.h(rect, constraintSet, i, motionController2.c);
                        } else if (motionLayout.L != 0) {
                            Log.e("MotionLayout", Debug.getLocation() + "no widget for  " + Debug.getName(childAt2) + " (" + childAt2.getClass().getName() + ")");
                        }
                    }
                }
                if (this.d == null) {
                    constraintWidgetD = d(this.b, childAt2);
                    if (constraintWidgetD != null) {
                        rectQ = motionLayout.q(constraintWidgetD);
                        ConstraintSet constraintSet2 = this.d;
                        width = motionLayout.getWidth();
                        height = motionLayout.getHeight();
                        w11 w11Var2 = motionController2.g;
                        i = constraintSet2.mRotate;
                        if (i != 0) {
                            MotionController.h(rectQ, rect, i, width, height);
                        } else {
                            rect = rectQ;
                        }
                        w11Var2.c = 1.0f;
                        w11Var2.d = 1.0f;
                        motionController2.g(w11Var2);
                        w11Var2.i(rect.left, rect.top, rect.width(), rect.height());
                        w11Var2.b(constraintSet2.getParameters(motionController2.c));
                        motionController2.i.h(rect, constraintSet2, i, motionController2.c);
                    } else if (motionLayout.L != 0) {
                        Log.e("MotionLayout", Debug.getLocation() + "no widget for  " + Debug.getName(childAt2) + " (" + childAt2.getClass().getName() + ")");
                    }
                }
            }
            i3++;
            map2 = map;
            iArr2 = iArr;
        }
        int[] iArr3 = iArr2;
        for (int i4 = 0; i4 < childCount; i4++) {
            MotionController motionController3 = (MotionController) sparseArray.get(iArr3[i4]);
            int animateRelativeTo = motionController3.getAnimateRelativeTo();
            if (animateRelativeTo != -1) {
                motionController3.setupRelative((MotionController) sparseArray.get(animateRelativeTo));
            }
        }
    }

    public final void b(int i, int i2) {
        MotionLayout motionLayout = this.g;
        int optimizationLevel = motionLayout.getOptimizationLevel();
        if (motionLayout.w == motionLayout.getStartState()) {
            ConstraintWidgetContainer constraintWidgetContainer = this.b;
            ConstraintSet constraintSet = this.d;
            motionLayout.resolveSystem(constraintWidgetContainer, optimizationLevel, (constraintSet == null || constraintSet.mRotate == 0) ? i : i2, (constraintSet == null || constraintSet.mRotate == 0) ? i2 : i);
            ConstraintSet constraintSet2 = this.c;
            if (constraintSet2 != null) {
                ConstraintWidgetContainer constraintWidgetContainer2 = this.a;
                int i3 = constraintSet2.mRotate;
                int i4 = i3 == 0 ? i : i2;
                if (i3 == 0) {
                    i = i2;
                }
                motionLayout.resolveSystem(constraintWidgetContainer2, optimizationLevel, i4, i);
                return;
            }
            return;
        }
        ConstraintSet constraintSet3 = this.c;
        if (constraintSet3 != null) {
            ConstraintWidgetContainer constraintWidgetContainer3 = this.a;
            int i5 = constraintSet3.mRotate;
            motionLayout.resolveSystem(constraintWidgetContainer3, optimizationLevel, i5 == 0 ? i : i2, i5 == 0 ? i2 : i);
        }
        ConstraintWidgetContainer constraintWidgetContainer4 = this.b;
        ConstraintSet constraintSet4 = this.d;
        int i6 = (constraintSet4 == null || constraintSet4.mRotate == 0) ? i : i2;
        if (constraintSet4 == null || constraintSet4.mRotate == 0) {
            i = i2;
        }
        motionLayout.resolveSystem(constraintWidgetContainer4, optimizationLevel, i6, i);
    }

    public final void e(ConstraintSet constraintSet, ConstraintSet constraintSet2) {
        this.c = constraintSet;
        this.d = constraintSet2;
        this.a = new ConstraintWidgetContainer();
        this.b = new ConstraintWidgetContainer();
        ConstraintWidgetContainer constraintWidgetContainer = this.a;
        MotionLayout motionLayout = this.g;
        constraintWidgetContainer.setMeasurer(((ConstraintLayout) motionLayout).mLayoutWidget.getMeasurer());
        this.b.setMeasurer(((ConstraintLayout) motionLayout).mLayoutWidget.getMeasurer());
        this.a.removeAllChildren();
        this.b.removeAllChildren();
        c(((ConstraintLayout) motionLayout).mLayoutWidget, this.a);
        c(((ConstraintLayout) motionLayout).mLayoutWidget, this.b);
        if (motionLayout.F > 0.5d) {
            if (constraintSet != null) {
                g(this.a, constraintSet);
            }
            g(this.b, constraintSet2);
        } else {
            g(this.b, constraintSet2);
            if (constraintSet != null) {
                g(this.a, constraintSet);
            }
        }
        this.a.setRtl(motionLayout.isRtl());
        this.a.updateHierarchy();
        this.b.setRtl(motionLayout.isRtl());
        this.b.updateHierarchy();
        ViewGroup.LayoutParams layoutParams = motionLayout.getLayoutParams();
        if (layoutParams != null) {
            if (layoutParams.width == -2) {
                ConstraintWidgetContainer constraintWidgetContainer2 = this.a;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                constraintWidgetContainer2.setHorizontalDimensionBehaviour(dimensionBehaviour);
                this.b.setHorizontalDimensionBehaviour(dimensionBehaviour);
            }
            if (layoutParams.height == -2) {
                ConstraintWidgetContainer constraintWidgetContainer3 = this.a;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                constraintWidgetContainer3.setVerticalDimensionBehaviour(dimensionBehaviour2);
                this.b.setVerticalDimensionBehaviour(dimensionBehaviour2);
            }
        }
    }

    public final void f() {
        MotionLayout motionLayout = this.g;
        int i = motionLayout.y;
        int i2 = motionLayout.z;
        int mode = View.MeasureSpec.getMode(i);
        int mode2 = View.MeasureSpec.getMode(i2);
        motionLayout.p0 = mode;
        motionLayout.q0 = mode2;
        b(i, i2);
        boolean z = true;
        if (!(motionLayout.getParent() instanceof MotionLayout) || mode != 1073741824 || mode2 != 1073741824) {
            b(i, i2);
            motionLayout.l0 = this.a.getWidth();
            motionLayout.m0 = this.a.getHeight();
            motionLayout.n0 = this.b.getWidth();
            int height = this.b.getHeight();
            motionLayout.o0 = height;
            motionLayout.mMeasureDuringTransition = (motionLayout.l0 == motionLayout.n0 && motionLayout.m0 == height) ? false : true;
        }
        int i3 = motionLayout.l0;
        int i4 = motionLayout.m0;
        int i5 = motionLayout.p0;
        if (i5 == Integer.MIN_VALUE || i5 == 0) {
            i3 = (int) ((motionLayout.r0 * (motionLayout.n0 - i3)) + i3);
        }
        int i6 = motionLayout.q0;
        if (i6 == Integer.MIN_VALUE || i6 == 0) {
            i4 = (int) ((motionLayout.r0 * (motionLayout.o0 - i4)) + i4);
        }
        boolean z2 = this.a.isWidthMeasuredTooSmall() || this.b.isWidthMeasuredTooSmall();
        if (!this.a.isHeightMeasuredTooSmall() && !this.b.isHeightMeasuredTooSmall()) {
            z = false;
        }
        motionLayout.resolveMeasuredDimension(i, i2, i3, i4, z2, z);
        motionLayout.setupMotionViews();
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void g(ConstraintWidgetContainer constraintWidgetContainer, ConstraintSet constraintSet) {
        SparseArray<ConstraintWidget> sparseArray = new SparseArray<>();
        Constraints.LayoutParams layoutParams = new Constraints.LayoutParams(-2, -2);
        sparseArray.clear();
        int i = 0;
        sparseArray.put(0, constraintWidgetContainer);
        MotionLayout motionLayout = this.g;
        sparseArray.put(motionLayout.getId(), constraintWidgetContainer);
        if (constraintSet != null && constraintSet.mRotate != 0) {
            ConstraintWidgetContainer constraintWidgetContainer2 = this.b;
            int optimizationLevel = motionLayout.getOptimizationLevel();
            int iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(motionLayout.getHeight(), BasicMeasure.EXACTLY);
            int iMakeMeasureSpec2 = View.MeasureSpec.makeMeasureSpec(motionLayout.getWidth(), BasicMeasure.EXACTLY);
            int i2 = MotionLayout.TOUCH_UP_COMPLETE;
            motionLayout.resolveSystem(constraintWidgetContainer2, optimizationLevel, iMakeMeasureSpec, iMakeMeasureSpec2);
        }
        ArrayList<ConstraintWidget> children = constraintWidgetContainer.getChildren();
        int size = children.size();
        int i3 = 0;
        while (i3 < size) {
            ConstraintWidget constraintWidget = children.get(i3);
            i3++;
            ConstraintWidget constraintWidget2 = constraintWidget;
            constraintWidget2.setAnimated(true);
            sparseArray.put(((View) constraintWidget2.getCompanionWidget()).getId(), constraintWidget2);
        }
        ArrayList<ConstraintWidget> children2 = constraintWidgetContainer.getChildren();
        int size2 = children2.size();
        int i4 = 0;
        while (i4 < size2) {
            int i5 = i4 + 1;
            ConstraintWidget constraintWidget3 = children2.get(i4);
            View view = (View) constraintWidget3.getCompanionWidget();
            constraintSet.applyToLayoutParams(view.getId(), layoutParams);
            constraintWidget3.setWidth(constraintSet.getWidth(view.getId()));
            constraintWidget3.setHeight(constraintSet.getHeight(view.getId()));
            if (view instanceof ConstraintHelper) {
                constraintSet.applyToHelper((ConstraintHelper) view, constraintWidget3, layoutParams, sparseArray);
                if (view instanceof androidx.constraintlayout.widget.Barrier) {
                    ((androidx.constraintlayout.widget.Barrier) view).validateParams();
                }
            }
            layoutParams.resolveLayoutDirection(motionLayout.getLayoutDirection());
            int i6 = MotionLayout.TOUCH_UP_COMPLETE;
            motionLayout.applyConstraintsFromLayoutParams(false, view, constraintWidget3, layoutParams, sparseArray);
            if (constraintSet.getVisibilityMode(view.getId()) == 1) {
                constraintWidget3.setVisibility(view.getVisibility());
            } else {
                constraintWidget3.setVisibility(constraintSet.getVisibility(view.getId()));
            }
            i4 = i5;
        }
        ArrayList<ConstraintWidget> children3 = constraintWidgetContainer.getChildren();
        int size3 = children3.size();
        while (i < size3) {
            ConstraintWidget constraintWidget4 = children3.get(i);
            i++;
            ConstraintWidget constraintWidget5 = constraintWidget4;
            if (constraintWidget5 instanceof VirtualLayout) {
                ConstraintHelper constraintHelper = (ConstraintHelper) constraintWidget5.getCompanionWidget();
                Helper helper = (Helper) constraintWidget5;
                constraintHelper.updatePreLayout(constraintWidgetContainer, helper, sparseArray);
                ((VirtualLayout) helper).captureWidgets();
            }
        }
    }
}
