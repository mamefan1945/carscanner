package androidx.viewpager2.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Rect;
import android.os.Bundle;
import android.os.Parcelable;
import android.os.SystemClock;
import android.util.AttributeSet;
import android.util.SparseArray;
import android.view.Gravity;
import android.view.MotionEvent;
import android.view.VelocityTracker;
import android.view.View;
import android.view.ViewConfiguration;
import android.view.ViewGroup;
import android.view.accessibility.AccessibilityNodeInfo;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.recyclerview.widget.RecyclerView;
import defpackage.af;
import defpackage.bd2;
import defpackage.cd2;
import defpackage.dd2;
import defpackage.dy1;
import defpackage.ed2;
import defpackage.hr1;
import defpackage.jj1;
import defpackage.my1;
import defpackage.qf;
import defpackage.u80;
import defpackage.uc2;
import defpackage.vc2;
import defpackage.yc2;
import defpackage.zh1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ViewPager2 extends ViewGroup {
    public static final int OFFSCREEN_PAGE_LIMIT_DEFAULT = -1;
    public static final int ORIENTATION_HORIZONTAL = 0;
    public static final int ORIENTATION_VERTICAL = 1;
    public static final int SCROLL_STATE_DRAGGING = 1;
    public static final int SCROLL_STATE_IDLE = 0;
    public static final int SCROLL_STATE_SETTLING = 2;
    public final Rect a;
    public final Rect b;
    public final a c;
    public int d;
    public boolean e;
    public final uc2 f;
    public yc2 g;
    public int h;
    public Parcelable i;
    public dd2 j;
    public cd2 k;
    public c l;
    public a m;
    public u80 n;
    public b o;
    public RecyclerView.ItemAnimator p;
    public boolean q;
    public boolean r;
    public int s;
    public bd2 t;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface PageTransformer {
        void transformPage(View view, float f);
    }

    public ViewPager2(Context context) {
        super(context);
        this.a = new Rect();
        this.b = new Rect();
        this.c = new a();
        this.e = false;
        this.f = new uc2(this, (byte) 0);
        this.h = -1;
        this.p = null;
        this.q = false;
        this.r = true;
        this.s = -1;
        a(context, null);
    }

    private void setOrientation(Context context, AttributeSet attributeSet) {
        int[] iArr = zh1.ViewPager2;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, iArr);
        ViewCompat.saveAttributeDataForStyleable(this, context, iArr, attributeSet, typedArrayObtainStyledAttributes, 0, 0);
        try {
            setOrientation(typedArrayObtainStyledAttributes.getInt(zh1.ViewPager2_android_orientation, 0));
        } finally {
            typedArrayObtainStyledAttributes.recycle();
        }
    }

    public final void a(Context context, AttributeSet attributeSet) {
        this.t = new bd2(this);
        dd2 dd2Var = new dd2(this, context);
        this.j = dd2Var;
        dd2Var.setId(View.generateViewId());
        this.j.setDescendantFocusability(131072);
        yc2 yc2Var = new yc2(this, context);
        this.g = yc2Var;
        this.j.setLayoutManager(yc2Var);
        this.j.setScrollingTouchSlop(1);
        setOrientation(context, attributeSet);
        this.j.setLayoutParams(new ViewGroup.LayoutParams(-1, -1));
        this.j.addOnChildAttachStateChangeListener(new vc2());
        c cVar = new c(this);
        this.l = cVar;
        this.n = new u80(this, cVar, this.j);
        cd2 cd2Var = new cd2(this);
        this.k = cd2Var;
        cd2Var.attachToRecyclerView(this.j);
        this.j.addOnScrollListener(this.l);
        a aVar = new a();
        this.m = aVar;
        this.l.a = aVar;
        d dVar = new d(this);
        e eVar = new e(this);
        this.m.a.add(dVar);
        this.m.a.add(eVar);
        bd2 bd2Var = this.t;
        dd2 dd2Var2 = this.j;
        bd2Var.getClass();
        dd2Var2.setImportantForAccessibility(2);
        bd2Var.c = new uc2(bd2Var, (byte) 1);
        ViewPager2 viewPager2 = bd2Var.d;
        if (viewPager2.getImportantForAccessibility() == 0) {
            viewPager2.setImportantForAccessibility(1);
        }
        a aVar2 = this.m;
        aVar2.a.add(this.c);
        b bVar = new b(this.g);
        this.o = bVar;
        this.m.a.add(bVar);
        dd2 dd2Var3 = this.j;
        attachViewToParent(dd2Var3, 0, dd2Var3.getLayoutParams());
    }

    public void addItemDecoration(RecyclerView.ItemDecoration itemDecoration) {
        this.j.addItemDecoration(itemDecoration);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void b() {
        RecyclerView.Adapter adapter;
        if (this.h == -1 || (adapter = getAdapter()) == 0) {
            return;
        }
        Parcelable parcelable = this.i;
        if (parcelable != null) {
            if (adapter instanceof dy1) {
                ((dy1) adapter).restoreState(parcelable);
            }
            this.i = null;
        }
        int iMax = Math.max(0, Math.min(this.h, adapter.getItemCount() - 1));
        this.d = iMax;
        this.h = -1;
        this.j.scrollToPosition(iMax);
        this.t.a();
    }

    public boolean beginFakeDrag() {
        u80 u80Var = this.n;
        c cVar = u80Var.b;
        if (cVar.f == 1) {
            return false;
        }
        u80Var.g = 0;
        u80Var.f = qf.HUE_RED;
        u80Var.h = SystemClock.uptimeMillis();
        VelocityTracker velocityTracker = u80Var.d;
        if (velocityTracker == null) {
            u80Var.d = VelocityTracker.obtain();
            u80Var.e = ViewConfiguration.get(u80Var.a.getContext()).getScaledMaximumFlingVelocity();
        } else {
            velocityTracker.clear();
        }
        cVar.e = 4;
        cVar.d(true);
        if (cVar.f != 0) {
            u80Var.c.stopScroll();
        }
        long j = u80Var.h;
        MotionEvent motionEventObtain = MotionEvent.obtain(j, j, 0, qf.HUE_RED, qf.HUE_RED, 0);
        u80Var.d.addMovement(motionEventObtain);
        motionEventObtain.recycle();
        return true;
    }

    public final void c() {
        cd2 cd2Var = this.k;
        if (cd2Var == null) {
            my1.k("Design assumption violated.");
            return;
        }
        View viewFindSnapView = cd2Var.findSnapView(this.g);
        if (viewFindSnapView == null) {
            return;
        }
        int position = this.g.getPosition(viewFindSnapView);
        if (position != this.d && getScrollState() == 0) {
            this.m.onPageSelected(position);
        }
        this.e = false;
    }

    @Override // android.view.View
    public final boolean canScrollHorizontally(int i) {
        return this.j.canScrollHorizontally(i);
    }

    @Override // android.view.View
    public final boolean canScrollVertically(int i) {
        return this.j.canScrollVertically(i);
    }

    @Override // android.view.ViewGroup, android.view.View
    public void dispatchRestoreInstanceState(SparseArray<Parcelable> sparseArray) {
        Parcelable parcelable = sparseArray.get(getId());
        if (parcelable instanceof ed2) {
            int i = ((ed2) parcelable).a;
            sparseArray.put(this.j.getId(), sparseArray.get(i));
            sparseArray.remove(i);
        }
        super.dispatchRestoreInstanceState(sparseArray);
        b();
    }

    public boolean endFakeDrag() {
        int[] iArrCalculateDistanceToFinalSnap;
        int i;
        u80 u80Var = this.n;
        c cVar = u80Var.b;
        boolean z = cVar.m;
        if (!z) {
            return false;
        }
        if (cVar.f != 1 || z) {
            cVar.m = false;
            cVar.e();
            hr1 hr1Var = cVar.g;
            if (hr1Var.c == 0) {
                int i2 = hr1Var.a;
                if (i2 != cVar.h) {
                    cVar.a(i2);
                }
                cVar.b(0);
                cVar.c();
            } else {
                cVar.b(2);
            }
        }
        VelocityTracker velocityTracker = u80Var.d;
        velocityTracker.computeCurrentVelocity(1000, u80Var.e);
        if (!u80Var.c.fling((int) velocityTracker.getXVelocity(), (int) velocityTracker.getYVelocity())) {
            ViewPager2 viewPager2 = u80Var.a;
            View viewFindSnapView = viewPager2.k.findSnapView(viewPager2.g);
            if (viewFindSnapView != null && ((i = (iArrCalculateDistanceToFinalSnap = viewPager2.k.calculateDistanceToFinalSnap(viewPager2.g, viewFindSnapView))[0]) != 0 || iArrCalculateDistanceToFinalSnap[1] != 0)) {
                viewPager2.j.smoothScrollBy(i, iArrCalculateDistanceToFinalSnap[1]);
            }
        }
        return true;
    }

    public boolean fakeDragBy(float f) {
        u80 u80Var = this.n;
        if (!u80Var.b.m) {
            return false;
        }
        float f2 = u80Var.f - f;
        u80Var.f = f2;
        int iRound = Math.round(f2 - u80Var.g);
        u80Var.g += iRound;
        long jUptimeMillis = SystemClock.uptimeMillis();
        boolean z = u80Var.a.getOrientation() == 0;
        int i = z ? iRound : 0;
        int i2 = z ? 0 : iRound;
        float f3 = qf.HUE_RED;
        float f4 = z ? u80Var.f : 0.0f;
        if (!z) {
            f3 = u80Var.f;
        }
        float f5 = f3;
        u80Var.c.scrollBy(i, i2);
        MotionEvent motionEventObtain = MotionEvent.obtain(u80Var.h, jUptimeMillis, 2, f4, f5, 0);
        u80Var.d.addMovement(motionEventObtain);
        motionEventObtain.recycle();
        return true;
    }

    @Override // android.view.ViewGroup, android.view.View
    public CharSequence getAccessibilityClassName() {
        this.t.getClass();
        this.t.getClass();
        return "androidx.viewpager.widget.ViewPager";
    }

    public RecyclerView.Adapter getAdapter() {
        return this.j.getAdapter();
    }

    public int getCurrentItem() {
        return this.d;
    }

    public RecyclerView.ItemDecoration getItemDecorationAt(int i) {
        return this.j.getItemDecorationAt(i);
    }

    public int getItemDecorationCount() {
        return this.j.getItemDecorationCount();
    }

    public int getOffscreenPageLimit() {
        return this.s;
    }

    public int getOrientation() {
        return this.g.getOrientation() == 1 ? 1 : 0;
    }

    public int getPageSize() {
        int height;
        int paddingBottom;
        dd2 dd2Var = this.j;
        if (getOrientation() == 0) {
            height = dd2Var.getWidth() - dd2Var.getPaddingLeft();
            paddingBottom = dd2Var.getPaddingRight();
        } else {
            height = dd2Var.getHeight() - dd2Var.getPaddingTop();
            paddingBottom = dd2Var.getPaddingBottom();
        }
        return height - paddingBottom;
    }

    public int getScrollState() {
        return this.l.f;
    }

    public void invalidateItemDecorations() {
        this.j.invalidateItemDecorations();
    }

    public boolean isFakeDragging() {
        return this.n.b.m;
    }

    public boolean isUserInputEnabled() {
        return this.r;
    }

    @Override // android.view.View
    public final void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
        int itemCount;
        int itemCount2;
        int itemCount3;
        super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
        bd2 bd2Var = this.t;
        bd2Var.getClass();
        AccessibilityNodeInfoCompat accessibilityNodeInfoCompatWrap = AccessibilityNodeInfoCompat.wrap(accessibilityNodeInfo);
        ViewPager2 viewPager2 = bd2Var.d;
        if (viewPager2.getAdapter() == null) {
            itemCount = 0;
            itemCount2 = 0;
        } else if (viewPager2.getOrientation() == 1) {
            itemCount = viewPager2.getAdapter().getItemCount();
            itemCount2 = 1;
        } else {
            itemCount2 = viewPager2.getAdapter().getItemCount();
            itemCount = 1;
        }
        accessibilityNodeInfoCompatWrap.setCollectionInfo(AccessibilityNodeInfoCompat.CollectionInfoCompat.obtain(itemCount, itemCount2, false, 0));
        RecyclerView.Adapter adapter = viewPager2.getAdapter();
        if (adapter == null || (itemCount3 = adapter.getItemCount()) == 0 || !viewPager2.isUserInputEnabled()) {
            return;
        }
        if (viewPager2.d > 0) {
            accessibilityNodeInfoCompatWrap.addAction(8192);
        }
        if (viewPager2.d < itemCount3 - 1) {
            accessibilityNodeInfoCompatWrap.addAction(4096);
        }
        accessibilityNodeInfoCompatWrap.setScrollable(true);
    }

    @Override // android.view.ViewGroup, android.view.View
    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
        int measuredWidth = this.j.getMeasuredWidth();
        int measuredHeight = this.j.getMeasuredHeight();
        int paddingLeft = getPaddingLeft();
        Rect rect = this.a;
        rect.left = paddingLeft;
        rect.right = (i3 - i) - getPaddingRight();
        rect.top = getPaddingTop();
        rect.bottom = (i4 - i2) - getPaddingBottom();
        Rect rect2 = this.b;
        Gravity.apply(8388659, measuredWidth, measuredHeight, rect, rect2);
        this.j.layout(rect2.left, rect2.top, rect2.right, rect2.bottom);
        if (this.e) {
            c();
        }
    }

    @Override // android.view.View
    public final void onMeasure(int i, int i2) {
        measureChild(this.j, i, i2);
        int measuredWidth = this.j.getMeasuredWidth();
        int measuredHeight = this.j.getMeasuredHeight();
        int measuredState = this.j.getMeasuredState();
        int paddingRight = getPaddingRight() + getPaddingLeft() + measuredWidth;
        int paddingBottom = getPaddingBottom() + getPaddingTop() + measuredHeight;
        setMeasuredDimension(View.resolveSizeAndState(Math.max(paddingRight, getSuggestedMinimumWidth()), i, measuredState), View.resolveSizeAndState(Math.max(paddingBottom, getSuggestedMinimumHeight()), i2, measuredState << 16));
    }

    @Override // android.view.View
    public final void onRestoreInstanceState(Parcelable parcelable) {
        if (!(parcelable instanceof ed2)) {
            super.onRestoreInstanceState(parcelable);
            return;
        }
        ed2 ed2Var = (ed2) parcelable;
        super.onRestoreInstanceState(ed2Var.getSuperState());
        this.h = ed2Var.b;
        this.i = ed2Var.c;
    }

    @Override // android.view.View
    public final Parcelable onSaveInstanceState() {
        ed2 ed2Var = new ed2(super.onSaveInstanceState());
        ed2Var.a = this.j.getId();
        int i = this.h;
        if (i == -1) {
            i = this.d;
        }
        ed2Var.b = i;
        Parcelable parcelable = this.i;
        if (parcelable != null) {
            ed2Var.c = parcelable;
            return ed2Var;
        }
        Object adapter = this.j.getAdapter();
        if (adapter instanceof dy1) {
            ed2Var.c = ((dy1) adapter).saveState();
        }
        return ed2Var;
    }

    @Override // android.view.ViewGroup
    public final void onViewAdded(View view) {
        throw new IllegalStateException("ViewPager2 does not support direct child views");
    }

    @Override // android.view.View
    public final boolean performAccessibilityAction(int i, Bundle bundle) {
        this.t.getClass();
        if (i != 8192 && i != 4096) {
            return super.performAccessibilityAction(i, bundle);
        }
        bd2 bd2Var = this.t;
        bd2Var.getClass();
        ViewPager2 viewPager2 = bd2Var.d;
        if (i != 8192 && i != 4096) {
            throw new IllegalStateException();
        }
        int currentItem = i == 8192 ? viewPager2.getCurrentItem() - 1 : viewPager2.getCurrentItem() + 1;
        if (viewPager2.isUserInputEnabled()) {
            viewPager2.setCurrentItemInternal(currentItem, true);
        }
        return true;
    }

    public void registerOnPageChangeCallback(OnPageChangeCallback onPageChangeCallback) {
        this.c.a.add(onPageChangeCallback);
    }

    public void removeItemDecoration(RecyclerView.ItemDecoration itemDecoration) {
        this.j.removeItemDecoration(itemDecoration);
    }

    public void removeItemDecorationAt(int i) {
        this.j.removeItemDecorationAt(i);
    }

    public void requestTransform() {
        if (this.o.b == null) {
            return;
        }
        c cVar = this.l;
        cVar.e();
        hr1 hr1Var = cVar.g;
        double d = ((double) hr1Var.a) + ((double) hr1Var.b);
        int i = (int) d;
        float f = (float) (d - ((double) i));
        this.o.onPageScrolled(i, f, Math.round(getPageSize() * f));
    }

    public void setAdapter(RecyclerView.Adapter adapter) {
        RecyclerView.Adapter adapter2 = this.j.getAdapter();
        bd2 bd2Var = this.t;
        if (adapter2 != null) {
            adapter2.unregisterAdapterDataObserver(bd2Var.c);
        } else {
            bd2Var.getClass();
        }
        uc2 uc2Var = this.f;
        if (adapter2 != null) {
            adapter2.unregisterAdapterDataObserver(uc2Var);
        }
        this.j.setAdapter(adapter);
        this.d = 0;
        b();
        bd2 bd2Var2 = this.t;
        bd2Var2.a();
        if (adapter != null) {
            adapter.registerAdapterDataObserver(bd2Var2.c);
        }
        if (adapter != null) {
            adapter.registerAdapterDataObserver(uc2Var);
        }
    }

    public void setCurrentItem(int i, boolean z) {
        if (isFakeDragging()) {
            my1.k("Cannot change current item when ViewPager2 is fake dragging");
        } else {
            setCurrentItemInternal(i, z);
        }
    }

    public void setCurrentItemInternal(int i, boolean z) {
        RecyclerView.Adapter adapter = getAdapter();
        if (adapter == null) {
            if (this.h != -1) {
                this.h = Math.max(i, 0);
                return;
            }
            return;
        }
        if (adapter.getItemCount() <= 0) {
            return;
        }
        int iMin = Math.min(Math.max(i, 0), adapter.getItemCount() - 1);
        int i2 = this.d;
        if (iMin == i2 && this.l.f == 0) {
            return;
        }
        if (iMin == i2 && z) {
            return;
        }
        double d = i2;
        this.d = iMin;
        this.t.a();
        c cVar = this.l;
        if (cVar.f != 0) {
            cVar.e();
            hr1 hr1Var = cVar.g;
            d = ((double) hr1Var.a) + ((double) hr1Var.b);
        }
        c cVar2 = this.l;
        cVar2.getClass();
        cVar2.e = z ? 2 : 3;
        cVar2.m = false;
        boolean z2 = cVar2.i != iMin;
        cVar2.i = iMin;
        cVar2.b(2);
        if (z2) {
            cVar2.a(iMin);
        }
        if (!z) {
            this.j.scrollToPosition(iMin);
            return;
        }
        double d2 = iMin;
        double dAbs = Math.abs(d2 - d);
        dd2 dd2Var = this.j;
        if (dAbs <= 3.0d) {
            dd2Var.smoothScrollToPosition(iMin);
            return;
        }
        dd2Var.scrollToPosition(d2 > d ? iMin - 3 : iMin + 3);
        dd2 dd2Var2 = this.j;
        dd2Var2.post(new af(iMin, dd2Var2));
    }

    @Override // android.view.View
    public void setLayoutDirection(int i) {
        super.setLayoutDirection(i);
        this.t.a();
    }

    public void setOffscreenPageLimit(int i) {
        if (i < 1 && i != -1) {
            jj1.h("Offscreen page limit must be OFFSCREEN_PAGE_LIMIT_DEFAULT or a number > 0");
        } else {
            this.s = i;
            this.j.requestLayout();
        }
    }

    public void setPageTransformer(PageTransformer pageTransformer) {
        boolean z = this.q;
        if (pageTransformer != null) {
            if (!z) {
                this.p = this.j.getItemAnimator();
                this.q = true;
            }
            this.j.setItemAnimator(null);
        } else if (z) {
            this.j.setItemAnimator(this.p);
            this.p = null;
            this.q = false;
        }
        b bVar = this.o;
        if (pageTransformer == bVar.b) {
            return;
        }
        bVar.b = pageTransformer;
        requestTransform();
    }

    public void setUserInputEnabled(boolean z) {
        this.r = z;
        this.t.a();
    }

    public void unregisterOnPageChangeCallback(OnPageChangeCallback onPageChangeCallback) {
        this.c.a.remove(onPageChangeCallback);
    }

    public void addItemDecoration(RecyclerView.ItemDecoration itemDecoration, int i) {
        this.j.addItemDecoration(itemDecoration, i);
    }

    public void setCurrentItem(int i) {
        setCurrentItem(i, true);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class OnPageChangeCallback {
        public void onPageScrollStateChanged(int i) {
        }

        public void onPageSelected(int i) {
        }

        public void onPageScrolled(int i, float f, int i2) {
        }
    }

    public void setOrientation(int i) {
        this.g.setOrientation(i);
        this.t.a();
    }

    public ViewPager2(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.a = new Rect();
        this.b = new Rect();
        this.c = new a();
        this.e = false;
        this.f = new uc2(this, (byte) 0);
        this.h = -1;
        this.p = null;
        this.q = false;
        this.r = true;
        this.s = -1;
        a(context, attributeSet);
    }

    public ViewPager2(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.a = new Rect();
        this.b = new Rect();
        this.c = new a();
        this.e = false;
        this.f = new uc2(this, (byte) 0);
        this.h = -1;
        this.p = null;
        this.q = false;
        this.r = true;
        this.s = -1;
        a(context, attributeSet);
    }

    public ViewPager2(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
        this.a = new Rect();
        this.b = new Rect();
        this.c = new a();
        this.e = false;
        this.f = new uc2(this, (byte) 0);
        this.h = -1;
        this.p = null;
        this.q = false;
        this.r = true;
        this.s = -1;
        a(context, attributeSet);
    }
}
