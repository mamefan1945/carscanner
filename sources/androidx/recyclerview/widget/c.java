package androidx.recyclerview.widget;

import android.view.View;
import android.view.ViewPropertyAnimator;
import defpackage.qf;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c implements Runnable {
    public final /* synthetic */ ArrayList a;
    public final /* synthetic */ l b;

    public c(l lVar, ArrayList arrayList) {
        this.b = lVar;
        this.a = arrayList;
    }

    @Override // java.lang.Runnable
    public final void run() {
        ArrayList arrayList = this.a;
        int size = arrayList.size();
        int i = 0;
        while (true) {
            l lVar = this.b;
            if (i >= size) {
                arrayList.clear();
                lVar.m.remove(arrayList);
                return;
            }
            Object obj = arrayList.get(i);
            i++;
            k kVar = (k) obj;
            RecyclerView.ViewHolder viewHolder = kVar.holder;
            int i2 = kVar.fromX;
            int i3 = kVar.fromY;
            int i4 = kVar.toX;
            int i5 = kVar.toY;
            View view = viewHolder.itemView;
            int i6 = i4 - i2;
            int i7 = i5 - i3;
            if (i6 != 0) {
                view.animate().translationX(qf.HUE_RED);
            }
            if (i7 != 0) {
                view.animate().translationY(qf.HUE_RED);
            }
            ViewPropertyAnimator viewPropertyAnimatorAnimate = view.animate();
            lVar.p.add(viewHolder);
            viewPropertyAnimatorAnimate.setDuration(lVar.getMoveDuration()).setListener(new g(lVar, viewHolder, i6, view, i7, viewPropertyAnimatorAnimate)).start();
        }
    }
}
