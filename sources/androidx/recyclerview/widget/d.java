package androidx.recyclerview.widget;

import android.view.View;
import android.view.ViewPropertyAnimator;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d implements Runnable {
    public final /* synthetic */ ArrayList a;
    public final /* synthetic */ l b;

    public d(l lVar, ArrayList arrayList) {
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
                lVar.l.remove(arrayList);
                return;
            }
            Object obj = arrayList.get(i);
            i++;
            RecyclerView.ViewHolder viewHolder = (RecyclerView.ViewHolder) obj;
            View view = viewHolder.itemView;
            ViewPropertyAnimator viewPropertyAnimatorAnimate = view.animate();
            lVar.o.add(viewHolder);
            viewPropertyAnimatorAnimate.alpha(1.0f).setDuration(lVar.getAddDuration()).setListener(new f(view, viewPropertyAnimatorAnimate, lVar, viewHolder)).start();
        }
    }
}
