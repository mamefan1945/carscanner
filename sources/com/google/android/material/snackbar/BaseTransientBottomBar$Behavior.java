package com.google.android.material.snackbar;

import android.view.MotionEvent;
import android.view.View;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import com.google.android.material.behavior.SwipeDismissBehavior;
import defpackage.aw;
import defpackage.gf;
import defpackage.jf;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BaseTransientBottomBar$Behavior extends SwipeDismissBehavior<View> {
    public final gf i;

    public BaseTransientBottomBar$Behavior() {
        gf gfVar = new gf();
        this.f = Math.min(Math.max(qf.HUE_RED, 0.1f), 1.0f);
        this.g = Math.min(Math.max(qf.HUE_RED, 0.6f), 1.0f);
        this.d = (byte) 0;
        this.i = gfVar;
    }

    @Override // com.google.android.material.behavior.SwipeDismissBehavior
    public final boolean a(View view) {
        this.i.getClass();
        return view instanceof jf;
    }

    @Override // com.google.android.material.behavior.SwipeDismissBehavior, androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public final boolean onInterceptTouchEvent(CoordinatorLayout coordinatorLayout, View view, MotionEvent motionEvent) {
        this.i.getClass();
        int actionMasked = motionEvent.getActionMasked();
        if (actionMasked != 0) {
            if (actionMasked == 1 || actionMasked == 3) {
                aw awVar = aw.b;
                if (awVar == null) {
                    awVar = new aw();
                    aw.b = awVar;
                }
                synchronized (awVar.a) {
                }
            }
        } else if (coordinatorLayout.isPointInChildBounds(view, (int) motionEvent.getX(), (int) motionEvent.getY())) {
            aw awVar2 = aw.b;
            if (awVar2 == null) {
                awVar2 = new aw();
                aw.b = awVar2;
            }
            awVar2.a();
        }
        return super.onInterceptTouchEvent(coordinatorLayout, view, motionEvent);
    }
}
