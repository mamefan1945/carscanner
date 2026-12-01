package androidx.viewpager2.adapter;

import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.os.Parcelable;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.widget.FrameLayout;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentActivity;
import androidx.fragment.app.FragmentManager;
import androidx.lifecycle.Lifecycle;
import androidx.recyclerview.widget.RecyclerView;
import defpackage.dy1;
import defpackage.eb;
import defpackage.jb;
import defpackage.jj1;
import defpackage.ld0;
import defpackage.md0;
import defpackage.my1;
import defpackage.nd0;
import defpackage.p5;
import defpackage.pd0;
import defpackage.qd0;
import defpackage.rd0;
import defpackage.tu0;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.concurrent.CopyOnWriteArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class FragmentStateAdapter extends RecyclerView.Adapter<FragmentViewHolder> implements dy1 {
    private static final long GRACE_WINDOW_TIME_MS = 10000;
    private static final String KEY_PREFIX_FRAGMENT = "f#";
    private static final String KEY_PREFIX_STATE = "s#";
    b mFragmentEventDispatcher;
    final FragmentManager mFragmentManager;
    private c mFragmentMaxLifecycleEnforcer;
    final tu0 mFragments;
    private boolean mHasStaleFragments;
    boolean mIsInGracePeriod;
    private final tu0 mItemIdToViewHolder;
    final Lifecycle mLifecycle;
    private final tu0 mSavedStates;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class FragmentTransactionCallback {
        public static final d a = new d();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface OnPostEventListener {
            void onPost();
        }

        public OnPostEventListener onFragmentMaxLifecyclePreUpdated(Fragment fragment, Lifecycle.State state) {
            return a;
        }

        public OnPostEventListener onFragmentPreAdded(Fragment fragment) {
            return a;
        }

        public OnPostEventListener onFragmentPreRemoved(Fragment fragment) {
            return a;
        }

        public OnPostEventListener onFragmentPreSavedInstanceState(Fragment fragment) {
            return a;
        }
    }

    public FragmentStateAdapter(FragmentManager fragmentManager, Lifecycle lifecycle) {
        this.mFragments = new tu0();
        this.mSavedStates = new tu0();
        this.mItemIdToViewHolder = new tu0();
        b bVar = new b();
        bVar.a = new CopyOnWriteArrayList();
        this.mFragmentEventDispatcher = bVar;
        this.mIsInGracePeriod = false;
        this.mHasStaleFragments = false;
        this.mFragmentManager = fragmentManager;
        this.mLifecycle = lifecycle;
        super.setHasStableIds(true);
    }

    public final Long a(int i) {
        Long lValueOf = null;
        for (int i2 = 0; i2 < this.mItemIdToViewHolder.j(); i2++) {
            if (((Integer) this.mItemIdToViewHolder.k(i2)).intValue() == i) {
                if (lValueOf != null) {
                    my1.k("Design assumption violated: a ViewHolder can only be bound to one item at a time.");
                    return null;
                }
                lValueOf = Long.valueOf(this.mItemIdToViewHolder.g(i2));
            }
        }
        return lValueOf;
    }

    public void addViewToContainer(View view, FrameLayout frameLayout) {
        if (frameLayout.getChildCount() > 1) {
            my1.k("Design assumption violated.");
            return;
        }
        if (view.getParent() == frameLayout) {
            return;
        }
        if (frameLayout.getChildCount() > 0) {
            frameLayout.removeAllViews();
        }
        if (view.getParent() != null) {
            ((ViewGroup) view.getParent()).removeView(view);
        }
        frameLayout.addView(view);
    }

    public final void b(long j) {
        ViewParent parent;
        Fragment fragment = (Fragment) this.mFragments.d(j);
        if (fragment == null) {
            return;
        }
        if (fragment.getView() != null && (parent = fragment.getView().getParent()) != null) {
            ((FrameLayout) parent).removeAllViews();
        }
        if (!containsItem(j)) {
            this.mSavedStates.i(j);
        }
        if (!fragment.isAdded()) {
            this.mFragments.i(j);
            return;
        }
        if (shouldDelayFragmentTransactions()) {
            this.mHasStaleFragments = true;
            return;
        }
        if (fragment.isAdded() && containsItem(j)) {
            b bVar = this.mFragmentEventDispatcher;
            bVar.getClass();
            ArrayList arrayList = new ArrayList();
            Iterator it = bVar.a.iterator();
            while (it.hasNext()) {
                arrayList.add(((FragmentTransactionCallback) it.next()).onFragmentPreSavedInstanceState(fragment));
            }
            Fragment.SavedState savedStateSaveFragmentInstanceState = this.mFragmentManager.saveFragmentInstanceState(fragment);
            this.mFragmentEventDispatcher.getClass();
            b.b(arrayList);
            this.mSavedStates.h(j, savedStateSaveFragmentInstanceState);
        }
        b bVar2 = this.mFragmentEventDispatcher;
        bVar2.getClass();
        ArrayList arrayList2 = new ArrayList();
        Iterator it2 = bVar2.a.iterator();
        while (it2.hasNext()) {
            arrayList2.add(((FragmentTransactionCallback) it2.next()).onFragmentPreRemoved(fragment));
        }
        try {
            this.mFragmentManager.beginTransaction().remove(fragment).commitNow();
            this.mFragments.i(j);
        } finally {
            this.mFragmentEventDispatcher.getClass();
            b.b(arrayList2);
        }
    }

    public boolean containsItem(long j) {
        return j >= 0 && j < ((long) getItemCount());
    }

    public abstract Fragment createFragment(int i);

    public void gcFragments() {
        Fragment fragment;
        View view;
        if (!this.mHasStaleFragments || shouldDelayFragmentTransactions()) {
            return;
        }
        jb jbVar = new jb(0);
        for (int i = 0; i < this.mFragments.j(); i++) {
            long jG = this.mFragments.g(i);
            if (!containsItem(jG)) {
                jbVar.add(Long.valueOf(jG));
                this.mItemIdToViewHolder.i(jG);
            }
        }
        if (!this.mIsInGracePeriod) {
            this.mHasStaleFragments = false;
            for (int i2 = 0; i2 < this.mFragments.j(); i2++) {
                long jG2 = this.mFragments.g(i2);
                if (this.mItemIdToViewHolder.f(jG2) < 0 && ((fragment = (Fragment) this.mFragments.d(jG2)) == null || (view = fragment.getView()) == null || view.getParent() == null)) {
                    jbVar.add(Long.valueOf(jG2));
                }
            }
        }
        eb ebVar = new eb(jbVar);
        while (ebVar.hasNext()) {
            b(((Long) ebVar.next()).longValue());
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public long getItemId(int i) {
        return i;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public void onAttachedToRecyclerView(RecyclerView recyclerView) {
        if (this.mFragmentMaxLifecycleEnforcer != null) {
            p5.g();
            return;
        }
        c cVar = new c(this);
        this.mFragmentMaxLifecycleEnforcer = cVar;
        cVar.d = c.a(recyclerView);
        pd0 pd0Var = new pd0(cVar);
        cVar.a = pd0Var;
        cVar.d.registerOnPageChangeCallback(pd0Var);
        qd0 qd0Var = new qd0(cVar);
        cVar.b = qd0Var;
        registerAdapterDataObserver(qd0Var);
        rd0 rd0Var = new rd0(cVar);
        cVar.c = rd0Var;
        this.mLifecycle.addObserver(rd0Var);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final void onBindViewHolder(FragmentViewHolder fragmentViewHolder, int i) {
        long itemId = fragmentViewHolder.getItemId();
        int id = ((FrameLayout) fragmentViewHolder.itemView).getId();
        Long lA = a(id);
        if (lA != null && lA.longValue() != itemId) {
            b(lA.longValue());
            this.mItemIdToViewHolder.i(lA.longValue());
        }
        this.mItemIdToViewHolder.h(itemId, Integer.valueOf(id));
        long itemId2 = getItemId(i);
        if (this.mFragments.f(itemId2) < 0) {
            Fragment fragmentCreateFragment = createFragment(i);
            fragmentCreateFragment.setInitialSavedState((Fragment.SavedState) this.mSavedStates.d(itemId2));
            this.mFragments.h(itemId2, fragmentCreateFragment);
        }
        if (((FrameLayout) fragmentViewHolder.itemView).isAttachedToWindow()) {
            placeFragmentInViewHolder(fragmentViewHolder);
        }
        gcFragments();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final FragmentViewHolder onCreateViewHolder(ViewGroup viewGroup, int i) {
        int i2 = FragmentViewHolder.a;
        FrameLayout frameLayout = new FrameLayout(viewGroup.getContext());
        frameLayout.setLayoutParams(new ViewGroup.LayoutParams(-1, -1));
        frameLayout.setId(View.generateViewId());
        frameLayout.setSaveEnabled(false);
        return new FragmentViewHolder(frameLayout);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public void onDetachedFromRecyclerView(RecyclerView recyclerView) {
        c cVar = this.mFragmentMaxLifecycleEnforcer;
        cVar.getClass();
        c.a(recyclerView).unregisterOnPageChangeCallback(cVar.a);
        FragmentStateAdapter fragmentStateAdapter = cVar.f;
        fragmentStateAdapter.unregisterAdapterDataObserver(cVar.b);
        fragmentStateAdapter.mLifecycle.removeObserver(cVar.c);
        cVar.d = null;
        this.mFragmentMaxLifecycleEnforcer = null;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final void onViewAttachedToWindow(FragmentViewHolder fragmentViewHolder) {
        placeFragmentInViewHolder(fragmentViewHolder);
        gcFragments();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final void onViewRecycled(FragmentViewHolder fragmentViewHolder) {
        Long lA = a(((FrameLayout) fragmentViewHolder.itemView).getId());
        if (lA != null) {
            b(lA.longValue());
            this.mItemIdToViewHolder.i(lA.longValue());
        }
    }

    public void placeFragmentInViewHolder(FragmentViewHolder fragmentViewHolder) {
        Fragment fragment = (Fragment) this.mFragments.d(fragmentViewHolder.getItemId());
        if (fragment == null) {
            my1.k("Design assumption violated.");
            return;
        }
        FrameLayout frameLayout = (FrameLayout) fragmentViewHolder.itemView;
        View view = fragment.getView();
        if (!fragment.isAdded() && view != null) {
            my1.k("Design assumption violated.");
            return;
        }
        if (fragment.isAdded() && view == null) {
            this.mFragmentManager.registerFragmentLifecycleCallbacks(new md0(this, fragment, frameLayout), false);
            return;
        }
        if (fragment.isAdded() && view.getParent() != null) {
            if (view.getParent() != frameLayout) {
                addViewToContainer(view, frameLayout);
                return;
            }
            return;
        }
        if (fragment.isAdded()) {
            addViewToContainer(view, frameLayout);
            return;
        }
        boolean zShouldDelayFragmentTransactions = shouldDelayFragmentTransactions();
        FragmentManager fragmentManager = this.mFragmentManager;
        if (zShouldDelayFragmentTransactions) {
            if (fragmentManager.isDestroyed()) {
                return;
            }
            this.mLifecycle.addObserver(new ld0(this, fragmentViewHolder));
            return;
        }
        fragmentManager.registerFragmentLifecycleCallbacks(new md0(this, fragment, frameLayout), false);
        b bVar = this.mFragmentEventDispatcher;
        bVar.getClass();
        ArrayList arrayList = new ArrayList();
        Iterator it = bVar.a.iterator();
        while (it.hasNext()) {
            arrayList.add(((FragmentTransactionCallback) it.next()).onFragmentPreAdded(fragment));
        }
        try {
            fragment.setMenuVisibility(false);
            this.mFragmentManager.beginTransaction().add(fragment, "f" + fragmentViewHolder.getItemId()).setMaxLifecycle(fragment, Lifecycle.State.STARTED).commitNow();
            this.mFragmentMaxLifecycleEnforcer.b(false);
        } finally {
            this.mFragmentEventDispatcher.getClass();
            b.b(arrayList);
        }
    }

    public void registerFragmentTransactionCallback(FragmentTransactionCallback fragmentTransactionCallback) {
        this.mFragmentEventDispatcher.a.add(fragmentTransactionCallback);
    }

    @Override // defpackage.dy1
    public final void restoreState(Parcelable parcelable) {
        if (this.mSavedStates.j() != 0 || this.mFragments.j() != 0) {
            my1.k("Expected the adapter to be 'fresh' while restoring state.");
            return;
        }
        Bundle bundle = (Bundle) parcelable;
        if (bundle.getClassLoader() == null) {
            bundle.setClassLoader(getClass().getClassLoader());
        }
        for (String str : bundle.keySet()) {
            if (str.startsWith(KEY_PREFIX_FRAGMENT) && str.length() > 2) {
                this.mFragments.h(Long.parseLong(str.substring(2)), this.mFragmentManager.getFragment(bundle, str));
            } else {
                if (!str.startsWith(KEY_PREFIX_STATE) || str.length() <= 2) {
                    jj1.h("Unexpected key in savedState: ".concat(str));
                    return;
                }
                long j = Long.parseLong(str.substring(2));
                Fragment.SavedState savedState = (Fragment.SavedState) bundle.getParcelable(str);
                if (containsItem(j)) {
                    this.mSavedStates.h(j, savedState);
                }
            }
        }
        if (this.mFragments.j() == 0) {
            return;
        }
        this.mHasStaleFragments = true;
        this.mIsInGracePeriod = true;
        gcFragments();
        Handler handler = new Handler(Looper.getMainLooper());
        a aVar = new a(this);
        this.mLifecycle.addObserver(new nd0(handler, aVar));
        handler.postDelayed(aVar, 10000L);
    }

    @Override // defpackage.dy1
    public final Parcelable saveState() {
        Bundle bundle = new Bundle(this.mSavedStates.j() + this.mFragments.j());
        for (int i = 0; i < this.mFragments.j(); i++) {
            long jG = this.mFragments.g(i);
            Fragment fragment = (Fragment) this.mFragments.d(jG);
            if (fragment != null && fragment.isAdded()) {
                this.mFragmentManager.putFragment(bundle, KEY_PREFIX_FRAGMENT + jG, fragment);
            }
        }
        for (int i2 = 0; i2 < this.mSavedStates.j(); i2++) {
            long jG2 = this.mSavedStates.g(i2);
            if (containsItem(jG2)) {
                bundle.putParcelable(KEY_PREFIX_STATE + jG2, (Parcelable) this.mSavedStates.d(jG2));
            }
        }
        return bundle;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final void setHasStableIds(boolean z) {
        throw new UnsupportedOperationException("Stable Ids are required for the adapter to function properly, and the adapter takes care of setting the flag.");
    }

    public boolean shouldDelayFragmentTransactions() {
        return this.mFragmentManager.isStateSaved();
    }

    public void unregisterFragmentTransactionCallback(FragmentTransactionCallback fragmentTransactionCallback) {
        this.mFragmentEventDispatcher.a.remove(fragmentTransactionCallback);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final boolean onFailedToRecycleView(FragmentViewHolder fragmentViewHolder) {
        return true;
    }

    public FragmentStateAdapter(Fragment fragment) {
        this(fragment.getChildFragmentManager(), fragment.getLifecycle());
    }

    public FragmentStateAdapter(FragmentActivity fragmentActivity) {
        this(fragmentActivity.getSupportFragmentManager(), fragmentActivity.getLifecycle());
    }
}
