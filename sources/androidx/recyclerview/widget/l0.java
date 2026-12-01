package androidx.recyclerview.widget;

import android.util.Log;
import defpackage.w3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l0 {
    public final /* synthetic */ RecyclerView a;

    public l0(RecyclerView recyclerView) {
        this.a = recyclerView;
    }

    public final void a(w3 w3Var) {
        byte b = w3Var.a;
        RecyclerView recyclerView = this.a;
        if (b == 1) {
            recyclerView.mLayout.onItemsAdded(recyclerView, w3Var.b, w3Var.d);
            return;
        }
        if (b == 2) {
            recyclerView.mLayout.onItemsRemoved(recyclerView, w3Var.b, w3Var.d);
        } else if (b == 4) {
            recyclerView.mLayout.onItemsUpdated(recyclerView, w3Var.b, w3Var.d, w3Var.c);
        } else {
            if (b != 8) {
                return;
            }
            recyclerView.mLayout.onItemsMoved(recyclerView, w3Var.b, w3Var.d, 1);
        }
    }

    public final RecyclerView.ViewHolder b(int i) {
        RecyclerView recyclerView = this.a;
        RecyclerView.ViewHolder viewHolderFindViewHolderForPosition = recyclerView.findViewHolderForPosition(i, true);
        if (viewHolderFindViewHolderForPosition != null) {
            b bVar = recyclerView.mChildHelper;
            if (!bVar.c.contains(viewHolderFindViewHolderForPosition.itemView)) {
                return viewHolderFindViewHolderForPosition;
            }
            if (RecyclerView.sVerboseLoggingEnabled) {
                Log.d("RecyclerView", "assuming view holder cannot be find because it is hidden");
            }
        }
        return null;
    }
}
