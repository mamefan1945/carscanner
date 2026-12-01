package androidx.viewpager2.adapter;

import android.view.ViewParent;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentTransaction;
import androidx.lifecycle.Lifecycle;
import androidx.recyclerview.widget.RecyclerView;
import androidx.viewpager2.widget.ViewPager2;
import defpackage.gi0;
import defpackage.pd0;
import defpackage.qd0;
import defpackage.rd0;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c {
    public pd0 a;
    public qd0 b;
    public rd0 c;
    public ViewPager2 d;
    public long e = -1;
    public final /* synthetic */ FragmentStateAdapter f;

    public c(FragmentStateAdapter fragmentStateAdapter) {
        this.f = fragmentStateAdapter;
    }

    public static ViewPager2 a(RecyclerView recyclerView) {
        ViewParent parent = recyclerView.getParent();
        if (parent instanceof ViewPager2) {
            return (ViewPager2) parent;
        }
        gi0.g(parent, "Expected ViewPager2 instance. Got: ");
        return null;
    }

    public final void b(boolean z) {
        int currentItem;
        Fragment fragment;
        FragmentStateAdapter fragmentStateAdapter = this.f;
        if (fragmentStateAdapter.shouldDelayFragmentTransactions() || this.d.getScrollState() != 0 || fragmentStateAdapter.mFragments.j() == 0 || fragmentStateAdapter.getItemCount() == 0 || (currentItem = this.d.getCurrentItem()) >= fragmentStateAdapter.getItemCount()) {
            return;
        }
        long itemId = fragmentStateAdapter.getItemId(currentItem);
        if ((itemId != this.e || z) && (fragment = (Fragment) fragmentStateAdapter.mFragments.d(itemId)) != null && fragment.isAdded()) {
            this.e = itemId;
            FragmentTransaction fragmentTransactionBeginTransaction = fragmentStateAdapter.mFragmentManager.beginTransaction();
            ArrayList arrayList = new ArrayList();
            int i = 0;
            Fragment fragment2 = null;
            for (int i2 = 0; i2 < fragmentStateAdapter.mFragments.j(); i2++) {
                long jG = fragmentStateAdapter.mFragments.g(i2);
                Fragment fragment3 = (Fragment) fragmentStateAdapter.mFragments.k(i2);
                if (fragment3.isAdded()) {
                    if (jG != this.e) {
                        Lifecycle.State state = Lifecycle.State.STARTED;
                        fragmentTransactionBeginTransaction.setMaxLifecycle(fragment3, state);
                        arrayList.add(fragmentStateAdapter.mFragmentEventDispatcher.a(fragment3, state));
                    } else {
                        fragment2 = fragment3;
                    }
                    fragment3.setMenuVisibility(jG == this.e);
                }
            }
            if (fragment2 != null) {
                Lifecycle.State state2 = Lifecycle.State.RESUMED;
                fragmentTransactionBeginTransaction.setMaxLifecycle(fragment2, state2);
                arrayList.add(fragmentStateAdapter.mFragmentEventDispatcher.a(fragment2, state2));
            }
            if (fragmentTransactionBeginTransaction.isEmpty()) {
                return;
            }
            fragmentTransactionBeginTransaction.commitNow();
            Collections.reverse(arrayList);
            int size = arrayList.size();
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                fragmentStateAdapter.mFragmentEventDispatcher.getClass();
                b.b((List) obj);
            }
        }
    }
}
