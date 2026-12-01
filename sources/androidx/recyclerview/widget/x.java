package androidx.recyclerview.widget;

import android.view.GestureDetector;
import android.view.MotionEvent;
import android.view.View;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x extends GestureDetector.SimpleOnGestureListener {
    public boolean a = true;
    public final /* synthetic */ ItemTouchHelper b;

    public x(ItemTouchHelper itemTouchHelper) {
        this.b = itemTouchHelper;
    }

    @Override // android.view.GestureDetector.SimpleOnGestureListener, android.view.GestureDetector.OnGestureListener
    public final boolean onDown(MotionEvent motionEvent) {
        return true;
    }

    @Override // android.view.GestureDetector.SimpleOnGestureListener, android.view.GestureDetector.OnGestureListener
    public final void onLongPress(MotionEvent motionEvent) {
        View viewE;
        RecyclerView.ViewHolder childViewHolder;
        ItemTouchHelper itemTouchHelper = this.b;
        ItemTouchHelper.Callback callback = itemTouchHelper.m;
        if (this.a && (viewE = itemTouchHelper.e(motionEvent)) != null && (childViewHolder = itemTouchHelper.r.getChildViewHolder(viewE)) != null && callback.hasDragFlag(itemTouchHelper.r, childViewHolder)) {
            int pointerId = motionEvent.getPointerId(0);
            int i = itemTouchHelper.l;
            if (pointerId == i) {
                int iFindPointerIndex = motionEvent.findPointerIndex(i);
                float x = motionEvent.getX(iFindPointerIndex);
                float y = motionEvent.getY(iFindPointerIndex);
                itemTouchHelper.d = x;
                itemTouchHelper.e = y;
                itemTouchHelper.i = qf.HUE_RED;
                itemTouchHelper.h = qf.HUE_RED;
                if (callback.isLongPressDragEnabled()) {
                    itemTouchHelper.i(childViewHolder, 2);
                }
            }
        }
    }
}
