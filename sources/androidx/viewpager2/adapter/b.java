package androidx.viewpager2.adapter;

import androidx.fragment.app.Fragment;
import androidx.lifecycle.Lifecycle;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import java.util.concurrent.CopyOnWriteArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b {
    public CopyOnWriteArrayList a;

    public static void b(List list) {
        Iterator it = list.iterator();
        while (it.hasNext()) {
            ((FragmentStateAdapter.FragmentTransactionCallback.OnPostEventListener) it.next()).onPost();
        }
    }

    public final ArrayList a(Fragment fragment, Lifecycle.State state) {
        ArrayList arrayList = new ArrayList();
        Iterator it = this.a.iterator();
        while (it.hasNext()) {
            arrayList.add(((FragmentStateAdapter.FragmentTransactionCallback) it.next()).onFragmentMaxLifecyclePreUpdated(fragment, state));
        }
        return arrayList;
    }
}
