package androidx.recyclerview.widget;

import android.view.MotionEvent;
import android.view.VelocityTracker;
import android.view.View;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s implements RecyclerView.OnItemTouchListener {
    public final /* synthetic */ ItemTouchHelper a;

    public s(ItemTouchHelper itemTouchHelper) {
        this.a = itemTouchHelper;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.OnItemTouchListener
    public final boolean onInterceptTouchEvent(RecyclerView recyclerView, MotionEvent motionEvent) {
        int iFindPointerIndex;
        ItemTouchHelper itemTouchHelper = this.a;
        itemTouchHelper.x.onTouchEvent(motionEvent);
        int actionMasked = motionEvent.getActionMasked();
        z zVar = null;
        if (actionMasked == 0) {
            itemTouchHelper.l = motionEvent.getPointerId(0);
            itemTouchHelper.d = motionEvent.getX();
            itemTouchHelper.e = motionEvent.getY();
            VelocityTracker velocityTracker = itemTouchHelper.t;
            if (velocityTracker != null) {
                velocityTracker.recycle();
            }
            itemTouchHelper.t = VelocityTracker.obtain();
            if (itemTouchHelper.c == null) {
                ArrayList arrayList = itemTouchHelper.p;
                if (!arrayList.isEmpty()) {
                    View viewE = itemTouchHelper.e(motionEvent);
                    for (int size = arrayList.size() - 1; size >= 0; size--) {
                        z zVar2 = (z) arrayList.get(size);
                        if (zVar2.e.itemView == viewE) {
                            zVar = zVar2;
                            break;
                        }
                    }
                }
                if (zVar != null) {
                    RecyclerView.ViewHolder viewHolder = zVar.e;
                    itemTouchHelper.d -= zVar.i;
                    itemTouchHelper.e -= zVar.j;
                    itemTouchHelper.d(viewHolder, true);
                    if (itemTouchHelper.a.remove(viewHolder.itemView)) {
                        itemTouchHelper.m.clearView(itemTouchHelper.r, viewHolder);
                    }
                    itemTouchHelper.i(viewHolder, zVar.f);
                    itemTouchHelper.j(itemTouchHelper.o, 0, motionEvent);
                }
            }
        } else if (actionMasked == 3 || actionMasked == 1) {
            itemTouchHelper.l = -1;
            itemTouchHelper.i(null, 0);
        } else {
            int i = itemTouchHelper.l;
            if (i != -1 && (iFindPointerIndex = motionEvent.findPointerIndex(i)) >= 0) {
                itemTouchHelper.b(actionMasked, iFindPointerIndex, motionEvent);
            }
        }
        VelocityTracker velocityTracker2 = itemTouchHelper.t;
        if (velocityTracker2 != null) {
            velocityTracker2.addMovement(motionEvent);
        }
        return itemTouchHelper.c != null;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.OnItemTouchListener
    public final void onRequestDisallowInterceptTouchEvent(boolean z) {
        if (z) {
            this.a.i(null, 0);
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.OnItemTouchListener
    public final void onTouchEvent(RecyclerView recyclerView, MotionEvent motionEvent) {
        ItemTouchHelper itemTouchHelper = this.a;
        r rVar = itemTouchHelper.s;
        itemTouchHelper.x.onTouchEvent(motionEvent);
        VelocityTracker velocityTracker = itemTouchHelper.t;
        if (velocityTracker != null) {
            velocityTracker.addMovement(motionEvent);
        }
        if (itemTouchHelper.l == -1) {
            return;
        }
        int actionMasked = motionEvent.getActionMasked();
        int iFindPointerIndex = motionEvent.findPointerIndex(itemTouchHelper.l);
        if (iFindPointerIndex >= 0) {
            itemTouchHelper.b(actionMasked, iFindPointerIndex, motionEvent);
        }
        RecyclerView.ViewHolder viewHolder = itemTouchHelper.c;
        if (viewHolder == null) {
            return;
        }
        if (actionMasked != 1) {
            if (actionMasked == 2) {
                if (iFindPointerIndex >= 0) {
                    itemTouchHelper.j(itemTouchHelper.o, iFindPointerIndex, motionEvent);
                    itemTouchHelper.h(viewHolder);
                    itemTouchHelper.r.removeCallbacks(rVar);
                    rVar.run();
                    itemTouchHelper.r.invalidate();
                    return;
                }
                return;
            }
            if (actionMasked != 3) {
                if (actionMasked != 6) {
                    return;
                }
                int actionIndex = motionEvent.getActionIndex();
                if (motionEvent.getPointerId(actionIndex) == itemTouchHelper.l) {
                    itemTouchHelper.l = motionEvent.getPointerId(actionIndex == 0 ? 1 : 0);
                    itemTouchHelper.j(itemTouchHelper.o, actionIndex, motionEvent);
                    return;
                }
                return;
            }
            VelocityTracker velocityTracker2 = itemTouchHelper.t;
            if (velocityTracker2 != null) {
                velocityTracker2.clear();
            }
        }
        itemTouchHelper.i(null, 0);
        itemTouchHelper.l = -1;
    }
}
