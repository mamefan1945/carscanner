package com.google.android.material.bottomsheet;

import android.content.Context;
import android.content.DialogInterface;
import android.graphics.Color;
import android.os.Bundle;
import android.util.TypedValue;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.widget.FrameLayout;
import androidx.appcompat.app.AppCompatDialog;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowCompat;
import defpackage.gw0;
import defpackage.hf;
import defpackage.hh1;
import defpackage.i1;
import defpackage.jw0;
import defpackage.nf1;
import defpackage.pg1;
import defpackage.sg;
import defpackage.uh1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BottomSheetDialog extends AppCompatDialog {
    public BottomSheetBehavior d;
    public FrameLayout e;
    public CoordinatorLayout f;
    public FrameLayout g;
    public boolean h;
    public boolean i;
    public boolean j;
    public boolean k;
    public c l;
    public final boolean m;
    public jw0 n;
    public final b o;

    public BottomSheetDialog(Context context, int i) {
        if (i == 0) {
            TypedValue typedValue = new TypedValue();
            i = context.getTheme().resolveAttribute(nf1.bottomSheetDialogTheme, typedValue, true) ? typedValue.resourceId : uh1.Theme_Design_Light_BottomSheetDialog;
        }
        super(context, i);
        this.i = true;
        this.j = true;
        this.o = new b(this);
        supportRequestWindowFeature(1);
        this.m = getContext().getTheme().obtainStyledAttributes(new int[]{nf1.enableEdgeToEdge}).getBoolean(0, false);
    }

    @Deprecated
    public static void setLightStatusBar(View view, boolean z) {
        int systemUiVisibility = view.getSystemUiVisibility();
        view.setSystemUiVisibility(z ? systemUiVisibility | 8192 : systemUiVisibility & (-8193));
    }

    public final void c() {
        if (this.e == null) {
            FrameLayout frameLayout = (FrameLayout) View.inflate(getContext(), hh1.design_bottom_sheet_dialog, null);
            this.e = frameLayout;
            this.f = (CoordinatorLayout) frameLayout.findViewById(pg1.coordinator);
            FrameLayout frameLayout2 = (FrameLayout) this.e.findViewById(pg1.design_bottom_sheet);
            this.g = frameLayout2;
            BottomSheetBehavior bottomSheetBehaviorFrom = BottomSheetBehavior.from(frameLayout2);
            this.d = bottomSheetBehaviorFrom;
            bottomSheetBehaviorFrom.addBottomSheetCallback(this.o);
            this.d.setHideable(this.i);
            this.n = new jw0(this.d, this.g);
        }
    }

    @Override // android.app.Dialog, android.content.DialogInterface
    public final void cancel() {
        BottomSheetBehavior<FrameLayout> behavior = getBehavior();
        if (!this.h || behavior.getState() == 5) {
            super.cancel();
        } else {
            behavior.setState(5);
        }
    }

    public final FrameLayout d(View view, int i, ViewGroup.LayoutParams layoutParams) {
        c();
        CoordinatorLayout coordinatorLayout = (CoordinatorLayout) this.e.findViewById(pg1.coordinator);
        byte b = 0;
        if (i != 0 && view == null) {
            view = getLayoutInflater().inflate(i, (ViewGroup) coordinatorLayout, false);
        }
        if (this.m) {
            ViewCompat.setOnApplyWindowInsetsListener(this.g, new a(this));
        }
        this.g.removeAllViews();
        FrameLayout frameLayout = this.g;
        if (layoutParams == null) {
            frameLayout.addView(view);
        } else {
            frameLayout.addView(view, layoutParams);
        }
        coordinatorLayout.findViewById(pg1.touch_outside).setOnClickListener(new i1(this, (byte) 3));
        ViewCompat.setAccessibilityDelegate(this.g, new sg(this, b));
        this.g.setOnTouchListener(new hf((byte) 1));
        return this.e;
    }

    public BottomSheetBehavior<FrameLayout> getBehavior() {
        if (this.d == null) {
            c();
        }
        return this.d;
    }

    public boolean getDismissWithAnimation() {
        return this.h;
    }

    public boolean getEdgeToEdgeEnabled() {
        return this.m;
    }

    @Override // android.app.Dialog, android.view.Window.Callback
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        Window window = getWindow();
        if (window != null) {
            boolean z = this.m && Color.alpha(window.getNavigationBarColor()) < 255;
            FrameLayout frameLayout = this.e;
            if (frameLayout != null) {
                frameLayout.setFitsSystemWindows(!z);
            }
            CoordinatorLayout coordinatorLayout = this.f;
            if (coordinatorLayout != null) {
                coordinatorLayout.setFitsSystemWindows(!z);
            }
            WindowCompat.setDecorFitsSystemWindows(window, !z);
            c cVar = this.l;
            if (cVar != null) {
                cVar.c(window);
            }
        }
        jw0 jw0Var = this.n;
        if (jw0Var == null) {
            return;
        }
        if (this.i) {
            jw0Var.a(false);
            return;
        }
        gw0 gw0Var = jw0Var.a;
        if (gw0Var != null) {
            gw0Var.c(jw0Var.c);
        }
    }

    @Override // androidx.appcompat.app.AppCompatDialog, androidx.activity.ComponentDialog, android.app.Dialog
    public final void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        Window window = getWindow();
        if (window != null) {
            window.setStatusBarColor(0);
            window.addFlags(Integer.MIN_VALUE);
            window.setLayout(-1, -1);
        }
    }

    @Override // android.app.Dialog, android.view.Window.Callback
    public final void onDetachedFromWindow() {
        gw0 gw0Var;
        c cVar = this.l;
        if (cVar != null) {
            cVar.c(null);
        }
        jw0 jw0Var = this.n;
        if (jw0Var == null || (gw0Var = jw0Var.a) == null) {
            return;
        }
        gw0Var.c(jw0Var.c);
    }

    @Override // androidx.activity.ComponentDialog, android.app.Dialog
    public final void onStart() {
        super.onStart();
        BottomSheetBehavior bottomSheetBehavior = this.d;
        if (bottomSheetBehavior == null || bottomSheetBehavior.getState() != 5) {
            return;
        }
        this.d.setState(4);
    }

    @Override // android.app.Dialog
    public final void setCancelable(boolean z) {
        jw0 jw0Var;
        super.setCancelable(z);
        if (this.i != z) {
            this.i = z;
            BottomSheetBehavior bottomSheetBehavior = this.d;
            if (bottomSheetBehavior != null) {
                bottomSheetBehavior.setHideable(z);
            }
            if (getWindow() == null || (jw0Var = this.n) == null) {
                return;
            }
            if (this.i) {
                jw0Var.a(false);
                return;
            }
            gw0 gw0Var = jw0Var.a;
            if (gw0Var != null) {
                gw0Var.c(jw0Var.c);
            }
        }
    }

    @Override // android.app.Dialog
    public final void setCanceledOnTouchOutside(boolean z) {
        super.setCanceledOnTouchOutside(z);
        if (z && !this.i) {
            this.i = true;
        }
        this.j = z;
        this.k = true;
    }

    @Override // androidx.appcompat.app.AppCompatDialog, androidx.activity.ComponentDialog, android.app.Dialog
    public final void setContentView(View view) {
        super.setContentView(d(view, 0, null));
    }

    public void setDismissWithAnimation(boolean z) {
        this.h = z;
    }

    @Override // androidx.appcompat.app.AppCompatDialog, androidx.activity.ComponentDialog, android.app.Dialog
    public final void setContentView(int i) {
        super.setContentView(d(null, i, null));
    }

    @Override // androidx.appcompat.app.AppCompatDialog, androidx.activity.ComponentDialog, android.app.Dialog
    public final void setContentView(View view, ViewGroup.LayoutParams layoutParams) {
        super.setContentView(d(view, 0, layoutParams));
    }

    public BottomSheetDialog(Context context, boolean z, DialogInterface.OnCancelListener onCancelListener) {
        super(context, z, onCancelListener);
        this.i = true;
        this.j = true;
        this.o = new b(this);
        supportRequestWindowFeature(1);
        this.i = z;
        this.m = getContext().getTheme().obtainStyledAttributes(new int[]{nf1.enableEdgeToEdge}).getBoolean(0, false);
    }

    public BottomSheetDialog(Context context) {
        this(context, 0);
        this.m = getContext().getTheme().obtainStyledAttributes(new int[]{nf1.enableEdgeToEdge}).getBoolean(0, false);
    }
}
