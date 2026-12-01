package com.google.android.material.floatingactionbutton;

import android.animation.Animator;
import android.animation.AnimatorSet;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.Rect;
import android.text.TextUtils;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.core.view.ViewCompat;
import com.google.android.material.appbar.AppBarLayout;
import com.google.android.material.bottomsheet.BottomSheetBehavior;
import com.google.android.material.button.MaterialButton;
import com.google.android.material.shape.ShapeAppearanceModel;
import defpackage.ao;
import defpackage.b2;
import defpackage.di1;
import defpackage.g9;
import defpackage.gv0;
import defpackage.iy;
import defpackage.kw0;
import defpackage.my1;
import defpackage.nf1;
import defpackage.qe;
import defpackage.rx0;
import defpackage.s70;
import defpackage.t70;
import defpackage.u70;
import defpackage.uh1;
import defpackage.v70;
import defpackage.wk;
import defpackage.x11;
import defpackage.y12;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ExtendedFloatingActionButton extends MaterialButton implements androidx.coordinatorlayout.widget.a {
    public static final int o = uh1.Widget_MaterialComponents_ExtendedFloatingActionButton_Icon;
    public static final wk p;
    public static final wk q;
    public static final wk r;
    public static final wk s;
    public byte a;
    public final t70 b;
    public final t70 c;
    public final v70 d;
    public final u70 e;
    public final int f;
    public int g;
    public int h;
    public final ExtendedFloatingActionButtonBehavior i;
    public boolean j;
    public boolean k;
    public boolean l;
    public int m;
    public int n;
    protected ColorStateList originalTextCsl;

    static {
        Class<Float> cls = Float.class;
        p = new wk(cls, "width", (byte) 10);
        q = new wk(cls, "height", (byte) 11);
        r = new wk(cls, "paddingStart", (byte) 12);
        s = new wk(cls, "paddingEnd", (byte) 13);
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public ExtendedFloatingActionButton(Context context, AttributeSet attributeSet, int i) {
        int i2 = o;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        this.a = (byte) 0;
        gv0 gv0Var = new gv0((byte) 4);
        v70 v70Var = new v70(this, gv0Var);
        this.d = v70Var;
        u70 u70Var = new u70(this, gv0Var);
        this.e = u70Var;
        this.j = true;
        this.k = false;
        this.l = false;
        Context context2 = getContext();
        this.i = new ExtendedFloatingActionButtonBehavior(context2, attributeSet);
        TypedArray typedArrayD = y12.d(context2, attributeSet, di1.ExtendedFloatingActionButton, i, i2, new int[0]);
        x11 x11VarA = x11.a(context2, typedArrayD, di1.ExtendedFloatingActionButton_showMotionSpec);
        x11 x11VarA2 = x11.a(context2, typedArrayD, di1.ExtendedFloatingActionButton_hideMotionSpec);
        x11 x11VarA3 = x11.a(context2, typedArrayD, di1.ExtendedFloatingActionButton_extendMotionSpec);
        x11 x11VarA4 = x11.a(context2, typedArrayD, di1.ExtendedFloatingActionButton_shrinkMotionSpec);
        this.f = typedArrayD.getDimensionPixelSize(di1.ExtendedFloatingActionButton_collapsedSize, -1);
        int i3 = typedArrayD.getInt(di1.ExtendedFloatingActionButton_extendStrategy, 1);
        this.g = ViewCompat.getPaddingStart(this);
        this.h = ViewCompat.getPaddingEnd(this);
        gv0 gv0Var2 = new gv0((byte) 4);
        s70 s70Var = new s70(this, (byte) 1);
        g9 g9Var = new g9(this, s70Var, (byte) 7, false);
        t70 t70Var = new t70(this, gv0Var2, i3 != 1 ? i3 != 2 ? new ao(this, g9Var, s70Var) : g9Var : s70Var, true);
        this.c = t70Var;
        t70 t70Var2 = new t70(this, gv0Var2, new s70(this, (byte) 0), false);
        this.b = t70Var2;
        v70Var.f = x11VarA;
        u70Var.f = x11VarA2;
        t70Var.f = x11VarA3;
        t70Var2.f = x11VarA4;
        typedArrayD.recycle();
        setShapeAppearanceModel(ShapeAppearanceModel.builder(context2, attributeSet, i, i2, ShapeAppearanceModel.PILL).build());
        this.originalTextCsl = getTextColors();
    }

    /* JADX WARN: Code duplicated, block: B:27:0x003f  */
    /* JADX WARN: Code duplicated, block: B:29:0x0045  */
    /* JADX WARN: Code duplicated, block: B:30:0x0047  */
    /* JADX WARN: Code duplicated, block: B:32:0x004d  */
    /* JADX WARN: Code duplicated, block: B:33:0x0056  */
    /* JADX WARN: Code duplicated, block: B:36:0x007b A[LOOP:0: B:35:0x0079->B:36:0x007b, LOOP_END] */
    public final void e(int i) {
        qe qeVar;
        int i2;
        AnimatorSet animatorSetA;
        ArrayList arrayList;
        int size;
        ViewGroup.LayoutParams layoutParams;
        if (i == 0) {
            qeVar = this.d;
        } else if (i == 1) {
            qeVar = this.e;
        } else if (i == 2) {
            qeVar = this.b;
        } else {
            if (i != 3) {
                my1.k(b2.j(i, "Unknown strategy type: "));
                return;
            }
            qeVar = this.c;
        }
        if (qeVar.h()) {
            return;
        }
        if (!ViewCompat.isLaidOut(this)) {
            int visibility = getVisibility();
            byte b = this.a;
            if (visibility == 0 ? b == 1 : b != 2) {
                if (this.l) {
                    if (!isInEditMode()) {
                        if (i == 2) {
                            layoutParams = getLayoutParams();
                            if (layoutParams != null) {
                                this.m = layoutParams.width;
                                this.n = layoutParams.height;
                            } else {
                                this.m = getWidth();
                                this.n = getHeight();
                            }
                        }
                        i2 = 0;
                        measure(0, 0);
                        animatorSetA = qeVar.a();
                        animatorSetA.addListener(new kw0(qeVar, (byte) 7));
                        arrayList = qeVar.c;
                        size = arrayList.size();
                        while (i2 < size) {
                            Object obj = arrayList.get(i2);
                            i2++;
                            animatorSetA.addListener((Animator.AnimatorListener) obj);
                        }
                        animatorSetA.start();
                        return;
                    }
                }
            }
        } else if (!isInEditMode()) {
            if (i == 2) {
                layoutParams = getLayoutParams();
                if (layoutParams != null) {
                    this.m = layoutParams.width;
                    this.n = layoutParams.height;
                } else {
                    this.m = getWidth();
                    this.n = getHeight();
                }
            }
            i2 = 0;
            measure(0, 0);
            animatorSetA = qeVar.a();
            animatorSetA.addListener(new kw0(qeVar, (byte) 7));
            arrayList = qeVar.c;
            size = arrayList.size();
            while (i2 < size) {
                Object obj2 = arrayList.get(i2);
                i2++;
                animatorSetA.addListener((Animator.AnimatorListener) obj2);
            }
            animatorSetA.start();
            return;
        }
        qeVar.g();
    }

    public final void f(ColorStateList colorStateList) {
        super.setTextColor(colorStateList);
    }

    @Override // androidx.coordinatorlayout.widget.a
    public CoordinatorLayout.Behavior<ExtendedFloatingActionButton> getBehavior() {
        return this.i;
    }

    public int getCollapsedPadding() {
        return (getCollapsedSize() - getIconSize()) / 2;
    }

    public int getCollapsedSize() {
        int i = this.f;
        if (i >= 0) {
            return i;
        }
        return getIconSize() + (Math.min(ViewCompat.getPaddingStart(this), ViewCompat.getPaddingEnd(this)) * 2);
    }

    public x11 getExtendMotionSpec() {
        return this.c.f;
    }

    public x11 getHideMotionSpec() {
        return this.e.f;
    }

    public x11 getShowMotionSpec() {
        return this.d.f;
    }

    public x11 getShrinkMotionSpec() {
        return this.b.f;
    }

    @Override // com.google.android.material.button.MaterialButton, android.widget.TextView, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        if (this.j && TextUtils.isEmpty(getText()) && getIcon() != null) {
            this.j = false;
            this.b.g();
        }
    }

    public void setAnimateShowBeforeLayout(boolean z) {
        this.l = z;
    }

    public void setExtendMotionSpec(x11 x11Var) {
        this.c.f = x11Var;
    }

    public void setExtendMotionSpecResource(int i) {
        setExtendMotionSpec(x11.b(getContext(), i));
    }

    public void setExtended(boolean z) {
        if (this.j == z) {
            return;
        }
        t70 t70Var = z ? this.c : this.b;
        if (t70Var.h()) {
            return;
        }
        t70Var.g();
    }

    public void setHideMotionSpec(x11 x11Var) {
        this.e.f = x11Var;
    }

    public void setHideMotionSpecResource(int i) {
        setHideMotionSpec(x11.b(getContext(), i));
    }

    @Override // android.widget.TextView, android.view.View
    public void setPadding(int i, int i2, int i3, int i4) {
        super.setPadding(i, i2, i3, i4);
        if (!this.j || this.k) {
            return;
        }
        this.g = ViewCompat.getPaddingStart(this);
        this.h = ViewCompat.getPaddingEnd(this);
    }

    @Override // android.widget.TextView, android.view.View
    public void setPaddingRelative(int i, int i2, int i3, int i4) {
        super.setPaddingRelative(i, i2, i3, i4);
        if (!this.j || this.k) {
            return;
        }
        this.g = i;
        this.h = i3;
    }

    public void setShowMotionSpec(x11 x11Var) {
        this.d.f = x11Var;
    }

    public void setShowMotionSpecResource(int i) {
        setShowMotionSpec(x11.b(getContext(), i));
    }

    public void setShrinkMotionSpec(x11 x11Var) {
        this.b.f = x11Var;
    }

    public void setShrinkMotionSpecResource(int i) {
        setShrinkMotionSpec(x11.b(getContext(), i));
    }

    @Override // android.widget.TextView
    public void setTextColor(int i) {
        super.setTextColor(i);
        this.originalTextCsl = getTextColors();
    }

    @Override // android.widget.TextView
    public void setTextColor(ColorStateList colorStateList) {
        super.setTextColor(colorStateList);
        this.originalTextCsl = getTextColors();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class ExtendedFloatingActionButtonBehavior<T extends ExtendedFloatingActionButton> extends CoordinatorLayout.Behavior<T> {
        public Rect a;
        public final boolean b;
        public final boolean c;

        public ExtendedFloatingActionButtonBehavior(Context context, AttributeSet attributeSet) {
            super(context, attributeSet);
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, di1.ExtendedFloatingActionButton_Behavior_Layout);
            this.b = typedArrayObtainStyledAttributes.getBoolean(di1.ExtendedFloatingActionButton_Behavior_Layout_behavior_autoHide, false);
            this.c = typedArrayObtainStyledAttributes.getBoolean(di1.ExtendedFloatingActionButton_Behavior_Layout_behavior_autoShrink, true);
            typedArrayObtainStyledAttributes.recycle();
        }

        public final boolean a(CoordinatorLayout coordinatorLayout, AppBarLayout appBarLayout, ExtendedFloatingActionButton extendedFloatingActionButton) {
            CoordinatorLayout.LayoutParams layoutParams = (CoordinatorLayout.LayoutParams) extendedFloatingActionButton.getLayoutParams();
            boolean z = this.b;
            boolean z2 = this.c;
            if ((!z && !z2) || layoutParams.getAnchorId() != appBarLayout.getId()) {
                return false;
            }
            Rect rect = this.a;
            if (rect == null) {
                rect = new Rect();
                this.a = rect;
            }
            iy.a(coordinatorLayout, appBarLayout, rect);
            if (rect.bottom <= appBarLayout.getMinimumHeightForVisibleOverlappingContent()) {
                int i = z2 ? 2 : 1;
                int i2 = ExtendedFloatingActionButton.o;
                extendedFloatingActionButton.e(i);
            } else {
                int i3 = z2 ? 3 : 0;
                int i4 = ExtendedFloatingActionButton.o;
                extendedFloatingActionButton.e(i3);
            }
            return true;
        }

        public final boolean b(View view, ExtendedFloatingActionButton extendedFloatingActionButton) {
            CoordinatorLayout.LayoutParams layoutParams = (CoordinatorLayout.LayoutParams) extendedFloatingActionButton.getLayoutParams();
            boolean z = this.b;
            boolean z2 = this.c;
            if ((!z && !z2) || layoutParams.getAnchorId() != view.getId()) {
                return false;
            }
            if (view.getTop() < (extendedFloatingActionButton.getHeight() / 2) + ((ViewGroup.MarginLayoutParams) ((CoordinatorLayout.LayoutParams) extendedFloatingActionButton.getLayoutParams())).topMargin) {
                int i = z2 ? 2 : 1;
                int i2 = ExtendedFloatingActionButton.o;
                extendedFloatingActionButton.e(i);
            } else {
                int i3 = z2 ? 3 : 0;
                int i4 = ExtendedFloatingActionButton.o;
                extendedFloatingActionButton.e(i3);
            }
            return true;
        }

        @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final boolean getInsetDodgeRect(CoordinatorLayout coordinatorLayout, View view, Rect rect) {
            return super.getInsetDodgeRect(coordinatorLayout, (ExtendedFloatingActionButton) view, rect);
        }

        @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final void onAttachedToLayoutParams(CoordinatorLayout.LayoutParams layoutParams) {
            if (layoutParams.dodgeInsetEdges == 0) {
                layoutParams.dodgeInsetEdges = 80;
            }
        }

        @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final boolean onDependentViewChanged(CoordinatorLayout coordinatorLayout, View view, View view2) {
            ExtendedFloatingActionButton extendedFloatingActionButton = (ExtendedFloatingActionButton) view;
            if (view2 instanceof AppBarLayout) {
                a(coordinatorLayout, (AppBarLayout) view2, extendedFloatingActionButton);
            } else {
                ViewGroup.LayoutParams layoutParams = view2.getLayoutParams();
                if (layoutParams instanceof CoordinatorLayout.LayoutParams ? ((CoordinatorLayout.LayoutParams) layoutParams).getBehavior() instanceof BottomSheetBehavior : false) {
                    b(view2, extendedFloatingActionButton);
                }
            }
            return false;
        }

        @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final boolean onLayoutChild(CoordinatorLayout coordinatorLayout, View view, int i) {
            ExtendedFloatingActionButton extendedFloatingActionButton = (ExtendedFloatingActionButton) view;
            List<View> dependencies = coordinatorLayout.getDependencies(extendedFloatingActionButton);
            int size = dependencies.size();
            for (int i2 = 0; i2 < size; i2++) {
                View view2 = dependencies.get(i2);
                if (!(view2 instanceof AppBarLayout)) {
                    ViewGroup.LayoutParams layoutParams = view2.getLayoutParams();
                    if ((layoutParams instanceof CoordinatorLayout.LayoutParams ? ((CoordinatorLayout.LayoutParams) layoutParams).getBehavior() instanceof BottomSheetBehavior : false) && b(view2, extendedFloatingActionButton)) {
                        break;
                    }
                } else {
                    if (a(coordinatorLayout, (AppBarLayout) view2, extendedFloatingActionButton)) {
                        break;
                    }
                }
            }
            coordinatorLayout.onLayoutChild(extendedFloatingActionButton, i);
            return true;
        }

        public ExtendedFloatingActionButtonBehavior() {
            this.b = false;
            this.c = true;
        }
    }

    public ExtendedFloatingActionButton(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.extendedFloatingActionButtonStyle);
    }
}
