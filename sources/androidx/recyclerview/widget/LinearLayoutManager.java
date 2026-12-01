package androidx.recyclerview.widget;

import android.content.Context;
import android.graphics.PointF;
import android.os.Bundle;
import android.os.Parcelable;
import android.util.AttributeSet;
import android.util.Log;
import android.view.View;
import android.view.accessibility.AccessibilityEvent;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.fragment.app.FragmentTransaction;
import defpackage.b2;
import defpackage.es0;
import defpackage.fs0;
import defpackage.jj1;
import defpackage.qf;
import defpackage.t31;
import defpackage.vm0;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LinearLayoutManager extends RecyclerView.LayoutManager implements vm0, u0 {
    static final boolean DEBUG = false;
    public static final int HORIZONTAL = 0;
    public static final int INVALID_OFFSET = Integer.MIN_VALUE;
    private static final float MAX_SCROLL_FACTOR = 0.33333334f;
    private static final String TAG = "LinearLayoutManager";
    public static final int VERTICAL = 1;
    final b0 mAnchorInfo;
    private int mInitialPrefetchItemCount;
    private boolean mLastStackFromEnd;
    private final es0 mLayoutChunkResult;
    private c0 mLayoutState;
    int mOrientation;
    OrientationHelper mOrientationHelper;
    fs0 mPendingSavedState;
    int mPendingScrollPosition;
    int mPendingScrollPositionOffset;
    private boolean mRecycleChildrenOnDetach;
    private int[] mReusableIntPair;
    private boolean mReverseLayout;
    boolean mShouldReverseLayout;
    private boolean mSmoothScrollbarEnabled;
    private boolean mStackFromEnd;

    public LinearLayoutManager(Context context, AttributeSet attributeSet, int i, int i2) {
        this.mOrientation = 1;
        this.mReverseLayout = false;
        this.mShouldReverseLayout = false;
        this.mStackFromEnd = false;
        this.mSmoothScrollbarEnabled = true;
        this.mPendingScrollPosition = -1;
        this.mPendingScrollPositionOffset = Integer.MIN_VALUE;
        this.mPendingSavedState = null;
        this.mAnchorInfo = new b0();
        this.mLayoutChunkResult = new es0();
        this.mInitialPrefetchItemCount = 2;
        this.mReusableIntPair = new int[2];
        RecyclerView.LayoutManager.Properties properties = RecyclerView.LayoutManager.getProperties(context, attributeSet, i, i2);
        setOrientation(properties.orientation);
        setReverseLayout(properties.reverseLayout);
        setStackFromEnd(properties.stackFromEnd);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void assertNotInLayoutOrScroll(String str) {
        if (this.mPendingSavedState == null) {
            super.assertNotInLayoutOrScroll(str);
        }
    }

    public void calculateExtraLayoutSpace(RecyclerView.State state, int[] iArr) {
        int i;
        int extraLayoutSpace = getExtraLayoutSpace(state);
        if (this.mLayoutState.f == -1) {
            i = 0;
        } else {
            i = extraLayoutSpace;
            extraLayoutSpace = 0;
        }
        iArr[0] = extraLayoutSpace;
        iArr[1] = i;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public boolean canScrollHorizontally() {
        return this.mOrientation == 0;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public boolean canScrollVertically() {
        return this.mOrientation == 1;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void collectAdjacentPrefetchPositions(int i, int i2, RecyclerView.State state, RecyclerView.LayoutManager.LayoutPrefetchRegistry layoutPrefetchRegistry) {
        if (this.mOrientation != 0) {
            i = i2;
        }
        if (getChildCount() == 0 || i == 0) {
            return;
        }
        ensureLayoutState();
        o(i > 0 ? 1 : -1, Math.abs(i), true, state);
        collectPrefetchPositionsForLayoutState(state, this.mLayoutState, layoutPrefetchRegistry);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void collectInitialPrefetchPositions(int i, RecyclerView.LayoutManager.LayoutPrefetchRegistry layoutPrefetchRegistry) {
        boolean z;
        int i2;
        fs0 fs0Var = this.mPendingSavedState;
        if (fs0Var == null || (i2 = fs0Var.a) < 0) {
            n();
            z = this.mShouldReverseLayout;
            i2 = this.mPendingScrollPosition;
            if (i2 == -1) {
                i2 = z ? i - 1 : 0;
            }
        } else {
            z = fs0Var.c;
        }
        int i3 = z ? -1 : 1;
        for (int i4 = 0; i4 < this.mInitialPrefetchItemCount && i2 >= 0 && i2 < i; i4++) {
            layoutPrefetchRegistry.addPosition(i2, 0);
            i2 += i3;
        }
    }

    public void collectPrefetchPositionsForLayoutState(RecyclerView.State state, c0 c0Var, RecyclerView.LayoutManager.LayoutPrefetchRegistry layoutPrefetchRegistry) {
        int i = c0Var.d;
        if (i < 0 || i >= state.getItemCount()) {
            return;
        }
        layoutPrefetchRegistry.addPosition(i, Math.max(0, c0Var.g));
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public int computeHorizontalScrollExtent(RecyclerView.State state) {
        return d(state);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public int computeHorizontalScrollOffset(RecyclerView.State state) {
        return e(state);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public int computeHorizontalScrollRange(RecyclerView.State state) {
        return f(state);
    }

    @Override // androidx.recyclerview.widget.u0
    public PointF computeScrollVectorForPosition(int i) {
        if (getChildCount() == 0) {
            return null;
        }
        int i2 = (i < getPosition(getChildAt(0))) != this.mShouldReverseLayout ? -1 : 1;
        return this.mOrientation == 0 ? new PointF(i2, qf.HUE_RED) : new PointF(qf.HUE_RED, i2);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public int computeVerticalScrollExtent(RecyclerView.State state) {
        return d(state);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public int computeVerticalScrollOffset(RecyclerView.State state) {
        return e(state);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public int computeVerticalScrollRange(RecyclerView.State state) {
        return f(state);
    }

    public int convertFocusDirectionToLayoutDirection(int i) {
        if (i == 1) {
            return (this.mOrientation != 1 && isLayoutRTL()) ? 1 : -1;
        }
        if (i == 2) {
            return (this.mOrientation != 1 && isLayoutRTL()) ? -1 : 1;
        }
        if (i == 17) {
            return this.mOrientation == 0 ? -1 : Integer.MIN_VALUE;
        }
        if (i == 33) {
            return this.mOrientation == 1 ? -1 : Integer.MIN_VALUE;
        }
        if (i != 66) {
            return (i == 130 && this.mOrientation == 1) ? 1 : Integer.MIN_VALUE;
        }
        return this.mOrientation == 0 ? 1 : Integer.MIN_VALUE;
    }

    public c0 createLayoutState() {
        c0 c0Var = new c0();
        c0Var.a = true;
        c0Var.h = 0;
        c0Var.i = 0;
        c0Var.k = null;
        return c0Var;
    }

    public final int d(RecyclerView.State state) {
        if (getChildCount() == 0) {
            return 0;
        }
        ensureLayoutState();
        return y0.a(state, this.mOrientationHelper, findFirstVisibleChildClosestToStart(!this.mSmoothScrollbarEnabled, true), findFirstVisibleChildClosestToEnd(!this.mSmoothScrollbarEnabled, true), this, this.mSmoothScrollbarEnabled);
    }

    public final int e(RecyclerView.State state) {
        if (getChildCount() == 0) {
            return 0;
        }
        ensureLayoutState();
        return y0.b(state, this.mOrientationHelper, findFirstVisibleChildClosestToStart(!this.mSmoothScrollbarEnabled, true), findFirstVisibleChildClosestToEnd(!this.mSmoothScrollbarEnabled, true), this, this.mSmoothScrollbarEnabled, this.mShouldReverseLayout);
    }

    public void ensureLayoutState() {
        if (this.mLayoutState == null) {
            this.mLayoutState = createLayoutState();
        }
    }

    public final int f(RecyclerView.State state) {
        if (getChildCount() == 0) {
            return 0;
        }
        ensureLayoutState();
        return y0.c(state, this.mOrientationHelper, findFirstVisibleChildClosestToStart(!this.mSmoothScrollbarEnabled, true), findFirstVisibleChildClosestToEnd(!this.mSmoothScrollbarEnabled, true), this, this.mSmoothScrollbarEnabled);
    }

    public int fill(RecyclerView.Recycler recycler, c0 c0Var, RecyclerView.State state, boolean z) {
        int i;
        int i2 = c0Var.c;
        int i3 = c0Var.g;
        if (i3 != Integer.MIN_VALUE) {
            if (i2 < 0) {
                c0Var.g = i3 + i2;
            }
            l(recycler, c0Var);
        }
        int i4 = c0Var.c + c0Var.h;
        es0 es0Var = this.mLayoutChunkResult;
        while (true) {
            if ((!c0Var.l && i4 <= 0) || (i = c0Var.d) < 0 || i >= state.getItemCount()) {
                break;
            }
            es0Var.mConsumed = 0;
            es0Var.mFinished = false;
            es0Var.mIgnoreConsumed = false;
            es0Var.mFocusable = false;
            layoutChunk(recycler, state, c0Var, es0Var);
            if (!es0Var.mFinished) {
                c0Var.b = (es0Var.mConsumed * c0Var.f) + c0Var.b;
                if (!es0Var.mIgnoreConsumed || c0Var.k != null || !state.isPreLayout()) {
                    int i5 = c0Var.c;
                    int i6 = es0Var.mConsumed;
                    c0Var.c = i5 - i6;
                    i4 -= i6;
                }
                int i7 = c0Var.g;
                if (i7 != Integer.MIN_VALUE) {
                    int i8 = i7 + es0Var.mConsumed;
                    c0Var.g = i8;
                    int i9 = c0Var.c;
                    if (i9 < 0) {
                        c0Var.g = i8 + i9;
                    }
                    l(recycler, c0Var);
                }
                if (z && es0Var.mFocusable) {
                    break;
                }
            } else {
                break;
            }
        }
        return i2 - c0Var.c;
    }

    public int findFirstCompletelyVisibleItemPosition() {
        View viewFindOneVisibleChild = findOneVisibleChild(0, getChildCount(), true, false);
        if (viewFindOneVisibleChild == null) {
            return -1;
        }
        return getPosition(viewFindOneVisibleChild);
    }

    public View findFirstVisibleChildClosestToEnd(boolean z, boolean z2) {
        return this.mShouldReverseLayout ? findOneVisibleChild(0, getChildCount(), z, z2) : findOneVisibleChild(getChildCount() - 1, -1, z, z2);
    }

    public View findFirstVisibleChildClosestToStart(boolean z, boolean z2) {
        return this.mShouldReverseLayout ? findOneVisibleChild(getChildCount() - 1, -1, z, z2) : findOneVisibleChild(0, getChildCount(), z, z2);
    }

    public int findFirstVisibleItemPosition() {
        View viewFindOneVisibleChild = findOneVisibleChild(0, getChildCount(), false, true);
        if (viewFindOneVisibleChild == null) {
            return -1;
        }
        return getPosition(viewFindOneVisibleChild);
    }

    public int findLastCompletelyVisibleItemPosition() {
        View viewFindOneVisibleChild = findOneVisibleChild(getChildCount() - 1, -1, true, false);
        if (viewFindOneVisibleChild == null) {
            return -1;
        }
        return getPosition(viewFindOneVisibleChild);
    }

    public int findLastVisibleItemPosition() {
        View viewFindOneVisibleChild = findOneVisibleChild(getChildCount() - 1, -1, false, true);
        if (viewFindOneVisibleChild == null) {
            return -1;
        }
        return getPosition(viewFindOneVisibleChild);
    }

    public View findOnePartiallyOrCompletelyInvisibleChild(int i, int i2) {
        int i3;
        int i4;
        ensureLayoutState();
        if (i2 <= i && i2 >= i) {
            return getChildAt(i);
        }
        if (this.mOrientationHelper.getDecoratedStart(getChildAt(i)) < this.mOrientationHelper.getStartAfterPadding()) {
            i3 = 16644;
            i4 = 16388;
        } else {
            i3 = 4161;
            i4 = FragmentTransaction.TRANSIT_FRAGMENT_OPEN;
        }
        return this.mOrientation == 0 ? this.mHorizontalBoundCheck.a(i, i2, i3, i4) : this.mVerticalBoundCheck.a(i, i2, i3, i4);
    }

    public View findOneVisibleChild(int i, int i2, boolean z, boolean z2) {
        ensureLayoutState();
        int i3 = z ? 24579 : 320;
        int i4 = z2 ? 320 : 0;
        return this.mOrientation == 0 ? this.mHorizontalBoundCheck.a(i, i2, i3, i4) : this.mVerticalBoundCheck.a(i, i2, i3, i4);
    }

    /* JADX WARN: Code duplicated, block: B:33:0x0073  */
    /* JADX WARN: Code duplicated, block: B:35:0x0077  */
    public View findReferenceChild(RecyclerView.Recycler recycler, RecyclerView.State state, boolean z, boolean z2) {
        int i;
        int childCount;
        int i2;
        ensureLayoutState();
        int childCount2 = getChildCount();
        if (z2) {
            childCount = getChildCount() - 1;
            i = -1;
            i2 = -1;
        } else {
            i = childCount2;
            childCount = 0;
            i2 = 1;
        }
        int itemCount = state.getItemCount();
        int startAfterPadding = this.mOrientationHelper.getStartAfterPadding();
        int endAfterPadding = this.mOrientationHelper.getEndAfterPadding();
        View view = null;
        View view2 = null;
        View view3 = null;
        while (childCount != i) {
            View childAt = getChildAt(childCount);
            int position = getPosition(childAt);
            int decoratedStart = this.mOrientationHelper.getDecoratedStart(childAt);
            int decoratedEnd = this.mOrientationHelper.getDecoratedEnd(childAt);
            if (position >= 0 && position < itemCount) {
                if (!((RecyclerView.LayoutParams) childAt.getLayoutParams()).isItemRemoved()) {
                    boolean z3 = decoratedEnd <= startAfterPadding && decoratedStart < startAfterPadding;
                    boolean z4 = decoratedStart >= endAfterPadding && decoratedEnd > endAfterPadding;
                    if (!z3 && !z4) {
                        return childAt;
                    }
                    if (z) {
                        if (z4) {
                            view2 = childAt;
                        } else if (view == null) {
                            view = childAt;
                        }
                    } else if (z3) {
                        view2 = childAt;
                    } else if (view == null) {
                        view = childAt;
                    }
                } else if (view3 == null) {
                    view3 = childAt;
                }
            }
            childCount += i2;
        }
        if (view != null) {
            return view;
        }
        return view2 != null ? view2 : view3;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public View findViewByPosition(int i) {
        int childCount = getChildCount();
        if (childCount == 0) {
            return null;
        }
        int position = i - getPosition(getChildAt(0));
        if (position >= 0 && position < childCount) {
            View childAt = getChildAt(position);
            if (getPosition(childAt) == i) {
                return childAt;
            }
        }
        return super.findViewByPosition(i);
    }

    public final int g(int i, RecyclerView.Recycler recycler, RecyclerView.State state, boolean z) {
        int endAfterPadding;
        int endAfterPadding2 = this.mOrientationHelper.getEndAfterPadding() - i;
        if (endAfterPadding2 <= 0) {
            return 0;
        }
        int i2 = -scrollBy(-endAfterPadding2, recycler, state);
        int i3 = i + i2;
        if (!z || (endAfterPadding = this.mOrientationHelper.getEndAfterPadding() - i3) <= 0) {
            return i2;
        }
        this.mOrientationHelper.offsetChildren(endAfterPadding);
        return endAfterPadding + i2;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public RecyclerView.LayoutParams generateDefaultLayoutParams() {
        return new RecyclerView.LayoutParams(-2, -2);
    }

    @Deprecated
    public int getExtraLayoutSpace(RecyclerView.State state) {
        if (state.hasTargetScrollPosition()) {
            return this.mOrientationHelper.getTotalSpace();
        }
        return 0;
    }

    public int getInitialPrefetchItemCount() {
        return this.mInitialPrefetchItemCount;
    }

    public int getOrientation() {
        return this.mOrientation;
    }

    public boolean getRecycleChildrenOnDetach() {
        return this.mRecycleChildrenOnDetach;
    }

    public boolean getReverseLayout() {
        return this.mReverseLayout;
    }

    public boolean getStackFromEnd() {
        return this.mStackFromEnd;
    }

    public final int h(int i, RecyclerView.Recycler recycler, RecyclerView.State state, boolean z) {
        int startAfterPadding;
        int startAfterPadding2 = i - this.mOrientationHelper.getStartAfterPadding();
        if (startAfterPadding2 <= 0) {
            return 0;
        }
        int i2 = -scrollBy(startAfterPadding2, recycler, state);
        int i3 = i + i2;
        if (!z || (startAfterPadding = i3 - this.mOrientationHelper.getStartAfterPadding()) <= 0) {
            return i2;
        }
        this.mOrientationHelper.offsetChildren(-startAfterPadding);
        return i2 - startAfterPadding;
    }

    public final View i() {
        return getChildAt(this.mShouldReverseLayout ? 0 : getChildCount() - 1);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public boolean isAutoMeasureEnabled() {
        return true;
    }

    public boolean isLayoutRTL() {
        return getLayoutDirection() == 1;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public boolean isLayoutReversed() {
        return this.mReverseLayout;
    }

    public boolean isSmoothScrollbarEnabled() {
        return this.mSmoothScrollbarEnabled;
    }

    public final View j() {
        return getChildAt(this.mShouldReverseLayout ? getChildCount() - 1 : 0);
    }

    public final void k() {
        Log.d(TAG, "internal representation of views on the screen");
        for (int i = 0; i < getChildCount(); i++) {
            View childAt = getChildAt(i);
            Log.d(TAG, "item " + getPosition(childAt) + ", coord:" + this.mOrientationHelper.getDecoratedStart(childAt));
        }
        Log.d(TAG, "==============");
    }

    public final void l(RecyclerView.Recycler recycler, c0 c0Var) {
        if (!c0Var.a || c0Var.l) {
            return;
        }
        int i = c0Var.g;
        int i2 = c0Var.i;
        if (c0Var.f == -1) {
            int childCount = getChildCount();
            if (i < 0) {
                return;
            }
            int end = (this.mOrientationHelper.getEnd() - i) + i2;
            if (this.mShouldReverseLayout) {
                for (int i3 = 0; i3 < childCount; i3++) {
                    View childAt = getChildAt(i3);
                    if (this.mOrientationHelper.getDecoratedStart(childAt) < end || this.mOrientationHelper.getTransformedStartWithDecoration(childAt) < end) {
                        m(recycler, 0, i3);
                        return;
                    }
                }
                return;
            }
            int i4 = childCount - 1;
            for (int i5 = i4; i5 >= 0; i5--) {
                View childAt2 = getChildAt(i5);
                if (this.mOrientationHelper.getDecoratedStart(childAt2) < end || this.mOrientationHelper.getTransformedStartWithDecoration(childAt2) < end) {
                    m(recycler, i4, i5);
                    return;
                }
            }
            return;
        }
        if (i < 0) {
            return;
        }
        int i6 = i - i2;
        int childCount2 = getChildCount();
        if (!this.mShouldReverseLayout) {
            for (int i7 = 0; i7 < childCount2; i7++) {
                View childAt3 = getChildAt(i7);
                if (this.mOrientationHelper.getDecoratedEnd(childAt3) > i6 || this.mOrientationHelper.getTransformedEndWithDecoration(childAt3) > i6) {
                    m(recycler, 0, i7);
                    return;
                }
            }
            return;
        }
        int i8 = childCount2 - 1;
        for (int i9 = i8; i9 >= 0; i9--) {
            View childAt4 = getChildAt(i9);
            if (this.mOrientationHelper.getDecoratedEnd(childAt4) > i6 || this.mOrientationHelper.getTransformedEndWithDecoration(childAt4) > i6) {
                m(recycler, i8, i9);
                return;
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:42:0x00b1  */
    public void layoutChunk(RecyclerView.Recycler recycler, RecyclerView.State state, c0 c0Var, es0 es0Var) {
        int decoratedMeasurementInOther;
        int i;
        int paddingLeft;
        int i2;
        int decoratedMeasurementInOther2;
        View viewB = c0Var.b(recycler);
        if (viewB == null) {
            es0Var.mFinished = true;
            return;
        }
        RecyclerView.LayoutParams layoutParams = (RecyclerView.LayoutParams) viewB.getLayoutParams();
        List list = c0Var.k;
        boolean z = this.mShouldReverseLayout;
        if (list == null) {
            if (z == (c0Var.f == -1)) {
                addView(viewB);
            } else {
                addView(viewB, 0);
            }
        } else {
            if (z == (c0Var.f == -1)) {
                addDisappearingView(viewB);
            } else {
                addDisappearingView(viewB, 0);
            }
        }
        measureChildWithMargins(viewB, 0, 0);
        es0Var.mConsumed = this.mOrientationHelper.getDecoratedMeasurement(viewB);
        if (this.mOrientation == 1) {
            if (isLayoutRTL()) {
                decoratedMeasurementInOther2 = getWidth() - getPaddingRight();
                paddingLeft = decoratedMeasurementInOther2 - this.mOrientationHelper.getDecoratedMeasurementInOther(viewB);
            } else {
                paddingLeft = getPaddingLeft();
                decoratedMeasurementInOther2 = this.mOrientationHelper.getDecoratedMeasurementInOther(viewB) + paddingLeft;
            }
            int i3 = c0Var.f;
            int i4 = c0Var.b;
            if (i3 == -1) {
                i2 = i4 - es0Var.mConsumed;
                decoratedMeasurementInOther = i4;
                i = decoratedMeasurementInOther2;
            } else {
                i = decoratedMeasurementInOther2;
                decoratedMeasurementInOther = es0Var.mConsumed + i4;
                i2 = i4;
            }
            layoutDecoratedWithMargins(viewB, paddingLeft, i2, i, decoratedMeasurementInOther);
            if (layoutParams.isItemRemoved() || layoutParams.isItemChanged()) {
                es0Var.mIgnoreConsumed = true;
            }
            es0Var.mFocusable = viewB.hasFocusable();
        }
        int paddingTop = getPaddingTop();
        decoratedMeasurementInOther = this.mOrientationHelper.getDecoratedMeasurementInOther(viewB) + paddingTop;
        int i5 = c0Var.f;
        int i6 = c0Var.b;
        if (i5 == -1) {
            i = i6;
            paddingLeft = i6 - es0Var.mConsumed;
        } else {
            i = es0Var.mConsumed + i6;
            paddingLeft = i6;
        }
        i2 = paddingTop;
        layoutDecoratedWithMargins(viewB, paddingLeft, i2, i, decoratedMeasurementInOther);
        if (layoutParams.isItemRemoved()) {
            es0Var.mIgnoreConsumed = true;
        } else {
            es0Var.mIgnoreConsumed = true;
        }
        es0Var.mFocusable = viewB.hasFocusable();
    }

    public final void m(RecyclerView.Recycler recycler, int i, int i2) {
        if (i == i2) {
            return;
        }
        if (i2 <= i) {
            while (i > i2) {
                removeAndRecycleViewAt(i, recycler);
                i--;
            }
        } else {
            for (int i3 = i2 - 1; i3 >= i; i3--) {
                removeAndRecycleViewAt(i3, recycler);
            }
        }
    }

    public final void n() {
        if (this.mOrientation == 1 || !isLayoutRTL()) {
            this.mShouldReverseLayout = this.mReverseLayout;
        } else {
            this.mShouldReverseLayout = !this.mReverseLayout;
        }
    }

    public final void o(int i, int i2, boolean z, RecyclerView.State state) {
        int startAfterPadding;
        this.mLayoutState.l = resolveIsInfinite();
        this.mLayoutState.f = i;
        int[] iArr = this.mReusableIntPair;
        iArr[0] = 0;
        iArr[1] = 0;
        calculateExtraLayoutSpace(state, iArr);
        int iMax = Math.max(0, this.mReusableIntPair[0]);
        int iMax2 = Math.max(0, this.mReusableIntPair[1]);
        boolean z2 = i == 1;
        c0 c0Var = this.mLayoutState;
        int i3 = z2 ? iMax2 : iMax;
        c0Var.h = i3;
        if (!z2) {
            iMax = iMax2;
        }
        c0Var.i = iMax;
        if (z2) {
            c0Var.h = this.mOrientationHelper.getEndPadding() + i3;
            View viewI = i();
            c0 c0Var2 = this.mLayoutState;
            c0Var2.e = this.mShouldReverseLayout ? -1 : 1;
            int position = getPosition(viewI);
            c0 c0Var3 = this.mLayoutState;
            c0Var2.d = position + c0Var3.e;
            c0Var3.b = this.mOrientationHelper.getDecoratedEnd(viewI);
            startAfterPadding = this.mOrientationHelper.getDecoratedEnd(viewI) - this.mOrientationHelper.getEndAfterPadding();
        } else {
            View viewJ = j();
            c0 c0Var4 = this.mLayoutState;
            c0Var4.h = this.mOrientationHelper.getStartAfterPadding() + c0Var4.h;
            c0 c0Var5 = this.mLayoutState;
            c0Var5.e = this.mShouldReverseLayout ? 1 : -1;
            int position2 = getPosition(viewJ);
            c0 c0Var6 = this.mLayoutState;
            c0Var5.d = position2 + c0Var6.e;
            c0Var6.b = this.mOrientationHelper.getDecoratedStart(viewJ);
            startAfterPadding = (-this.mOrientationHelper.getDecoratedStart(viewJ)) + this.mOrientationHelper.getStartAfterPadding();
        }
        c0 c0Var7 = this.mLayoutState;
        c0Var7.c = i2;
        if (z) {
            c0Var7.c = i2 - startAfterPadding;
        }
        c0Var7.g = startAfterPadding;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void onDetachedFromWindow(RecyclerView recyclerView, RecyclerView.Recycler recycler) {
        super.onDetachedFromWindow(recyclerView, recycler);
        if (this.mRecycleChildrenOnDetach) {
            removeAndRecycleAllViews(recycler);
            recycler.clear();
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public View onFocusSearchFailed(View view, int i, RecyclerView.Recycler recycler, RecyclerView.State state) {
        int iConvertFocusDirectionToLayoutDirection;
        View viewFindOnePartiallyOrCompletelyInvisibleChild;
        n();
        if (getChildCount() != 0 && (iConvertFocusDirectionToLayoutDirection = convertFocusDirectionToLayoutDirection(i)) != Integer.MIN_VALUE) {
            ensureLayoutState();
            o(iConvertFocusDirectionToLayoutDirection, (int) (this.mOrientationHelper.getTotalSpace() * MAX_SCROLL_FACTOR), false, state);
            c0 c0Var = this.mLayoutState;
            c0Var.g = Integer.MIN_VALUE;
            c0Var.a = false;
            fill(recycler, c0Var, state, true);
            boolean z = this.mShouldReverseLayout;
            if (iConvertFocusDirectionToLayoutDirection == -1) {
                viewFindOnePartiallyOrCompletelyInvisibleChild = z ? findOnePartiallyOrCompletelyInvisibleChild(getChildCount() - 1, -1) : findOnePartiallyOrCompletelyInvisibleChild(0, getChildCount());
            } else {
                viewFindOnePartiallyOrCompletelyInvisibleChild = z ? findOnePartiallyOrCompletelyInvisibleChild(0, getChildCount()) : findOnePartiallyOrCompletelyInvisibleChild(getChildCount() - 1, -1);
            }
            View viewJ = iConvertFocusDirectionToLayoutDirection == -1 ? j() : i();
            if (!viewJ.hasFocusable()) {
                return viewFindOnePartiallyOrCompletelyInvisibleChild;
            }
            if (viewFindOnePartiallyOrCompletelyInvisibleChild != null) {
                return viewJ;
            }
        }
        return null;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void onInitializeAccessibilityEvent(AccessibilityEvent accessibilityEvent) {
        super.onInitializeAccessibilityEvent(accessibilityEvent);
        if (getChildCount() > 0) {
            accessibilityEvent.setFromIndex(findFirstVisibleItemPosition());
            accessibilityEvent.setToIndex(findLastVisibleItemPosition());
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void onInitializeAccessibilityNodeInfo(RecyclerView.Recycler recycler, RecyclerView.State state, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        super.onInitializeAccessibilityNodeInfo(recycler, state, accessibilityNodeInfoCompat);
        RecyclerView.Adapter adapter = this.mRecyclerView.mAdapter;
        if (adapter == null || adapter.getItemCount() <= 0) {
            return;
        }
        accessibilityNodeInfoCompat.addAction(AccessibilityNodeInfoCompat.AccessibilityActionCompat.ACTION_SCROLL_TO_POSITION);
    }

    /* JADX WARN: Code duplicated, block: B:100:0x01c8  */
    /* JADX WARN: Code duplicated, block: B:103:0x01d6  */
    /* JADX WARN: Code duplicated, block: B:107:0x01f6 A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:109:0x01fa  */
    /* JADX WARN: Code duplicated, block: B:111:0x01fd A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:113:0x0201  */
    /* JADX WARN: Code duplicated, block: B:115:0x0204 A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:116:0x0206  */
    /* JADX WARN: Code duplicated, block: B:118:0x020a  */
    /* JADX WARN: Code duplicated, block: B:120:0x020e  */
    /* JADX WARN: Code duplicated, block: B:122:0x0215  */
    /* JADX WARN: Code duplicated, block: B:123:0x021b  */
    /* JADX WARN: Code duplicated, block: B:83:0x0175  */
    /* JADX WARN: Code duplicated, block: B:85:0x017b  */
    /* JADX WARN: Code duplicated, block: B:92:0x01a0  */
    /* JADX WARN: Code duplicated, block: B:95:0x01a8  */
    /* JADX WARN: Code duplicated, block: B:99:0x01ba  */
    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void onLayoutChildren(RecyclerView.Recycler recycler, RecyclerView.State state) {
        int itemCount;
        View focusedChild;
        boolean z;
        boolean z2;
        View viewFindReferenceChild;
        boolean z3;
        OrientationHelper orientationHelper;
        int decoratedStart;
        int decoratedEnd;
        int startAfterPadding;
        int endAfterPadding;
        boolean z4;
        boolean z5;
        RecyclerView.LayoutParams layoutParams;
        int i;
        int i2;
        int i3;
        int i4;
        int i5;
        int iG;
        int i6;
        View viewFindViewByPosition;
        int decoratedStart2;
        int endAfterPadding2;
        int i7;
        int i8 = -1;
        if (!(this.mPendingSavedState == null && this.mPendingScrollPosition == -1) && state.getItemCount() == 0) {
            removeAndRecycleAllViews(recycler);
            return;
        }
        fs0 fs0Var = this.mPendingSavedState;
        if (fs0Var != null && (i7 = fs0Var.a) >= 0) {
            this.mPendingScrollPosition = i7;
        }
        ensureLayoutState();
        this.mLayoutState.a = false;
        n();
        View focusedChild2 = getFocusedChild();
        b0 b0Var = this.mAnchorInfo;
        boolean z6 = true;
        if (!b0Var.e || this.mPendingScrollPosition != -1 || this.mPendingSavedState != null) {
            b0Var.c();
            b0 b0Var2 = this.mAnchorInfo;
            b0Var2.d = this.mShouldReverseLayout ^ this.mStackFromEnd;
            if (state.isPreLayout() || (i = this.mPendingScrollPosition) == -1) {
                if (getChildCount() != 0) {
                    focusedChild = getFocusedChild();
                    if (focusedChild != null) {
                        layoutParams = (RecyclerView.LayoutParams) focusedChild.getLayoutParams();
                        if (!layoutParams.isItemRemoved() || layoutParams.getViewLayoutPosition() < 0 || layoutParams.getViewLayoutPosition() >= state.getItemCount()) {
                            z = this.mLastStackFromEnd;
                            z2 = this.mStackFromEnd;
                            if (z == z2 || (viewFindReferenceChild = findReferenceChild(recycler, state, b0Var2.d, z2)) == null) {
                                b0Var2.a();
                                if (this.mStackFromEnd) {
                                    itemCount = state.getItemCount() - 1;
                                } else {
                                    itemCount = 0;
                                }
                                b0Var2.b = itemCount;
                            } else {
                                int position = getPosition(viewFindReferenceChild);
                                z3 = b0Var2.d;
                                orientationHelper = b0Var2.a;
                                if (z3) {
                                    b0Var2.c = b0Var2.a.getTotalSpaceChange() + orientationHelper.getDecoratedEnd(viewFindReferenceChild);
                                } else {
                                    b0Var2.c = orientationHelper.getDecoratedStart(viewFindReferenceChild);
                                }
                                b0Var2.b = position;
                                if (!state.isPreLayout() && supportsPredictiveItemAnimations()) {
                                    decoratedStart = this.mOrientationHelper.getDecoratedStart(viewFindReferenceChild);
                                    decoratedEnd = this.mOrientationHelper.getDecoratedEnd(viewFindReferenceChild);
                                    startAfterPadding = this.mOrientationHelper.getStartAfterPadding();
                                    endAfterPadding = this.mOrientationHelper.getEndAfterPadding();
                                    if (decoratedEnd <= startAfterPadding || decoratedStart >= startAfterPadding) {
                                        z4 = false;
                                    } else {
                                        z4 = true;
                                    }
                                    if (decoratedStart >= endAfterPadding || decoratedEnd <= endAfterPadding) {
                                        z5 = false;
                                    } else {
                                        z5 = true;
                                    }
                                    if (z4 || z5) {
                                        if (b0Var2.d) {
                                            startAfterPadding = endAfterPadding;
                                        }
                                        b0Var2.c = startAfterPadding;
                                    }
                                }
                            }
                        } else {
                            b0Var2.b(getPosition(focusedChild), focusedChild);
                        }
                    } else {
                        z = this.mLastStackFromEnd;
                        z2 = this.mStackFromEnd;
                        if (z == z2) {
                            b0Var2.a();
                            if (this.mStackFromEnd) {
                                itemCount = state.getItemCount() - 1;
                            } else {
                                itemCount = 0;
                            }
                            b0Var2.b = itemCount;
                        } else {
                            int position2 = getPosition(viewFindReferenceChild);
                            z3 = b0Var2.d;
                            orientationHelper = b0Var2.a;
                            if (z3) {
                                b0Var2.c = b0Var2.a.getTotalSpaceChange() + orientationHelper.getDecoratedEnd(viewFindReferenceChild);
                            } else {
                                b0Var2.c = orientationHelper.getDecoratedStart(viewFindReferenceChild);
                            }
                            b0Var2.b = position2;
                            if (!state.isPreLayout()) {
                                decoratedStart = this.mOrientationHelper.getDecoratedStart(viewFindReferenceChild);
                                decoratedEnd = this.mOrientationHelper.getDecoratedEnd(viewFindReferenceChild);
                                startAfterPadding = this.mOrientationHelper.getStartAfterPadding();
                                endAfterPadding = this.mOrientationHelper.getEndAfterPadding();
                                if (decoratedEnd <= startAfterPadding) {
                                    z4 = false;
                                } else {
                                    z4 = false;
                                }
                                if (decoratedStart >= endAfterPadding) {
                                    z5 = false;
                                } else {
                                    z5 = false;
                                }
                                if (z4) {
                                    if (b0Var2.d) {
                                        startAfterPadding = endAfterPadding;
                                    }
                                    b0Var2.c = startAfterPadding;
                                } else {
                                    if (b0Var2.d) {
                                        startAfterPadding = endAfterPadding;
                                    }
                                    b0Var2.c = startAfterPadding;
                                }
                            }
                        }
                    }
                } else {
                    b0Var2.a();
                    if (this.mStackFromEnd) {
                        itemCount = state.getItemCount() - 1;
                    } else {
                        itemCount = 0;
                    }
                    b0Var2.b = itemCount;
                }
            } else if (i < 0 || i >= state.getItemCount()) {
                this.mPendingScrollPosition = -1;
                this.mPendingScrollPositionOffset = Integer.MIN_VALUE;
                if (getChildCount() != 0) {
                    focusedChild = getFocusedChild();
                    if (focusedChild != null) {
                        layoutParams = (RecyclerView.LayoutParams) focusedChild.getLayoutParams();
                        if (layoutParams.isItemRemoved()) {
                            z = this.mLastStackFromEnd;
                            z2 = this.mStackFromEnd;
                            if (z == z2) {
                                b0Var2.a();
                                if (this.mStackFromEnd) {
                                    itemCount = state.getItemCount() - 1;
                                } else {
                                    itemCount = 0;
                                }
                                b0Var2.b = itemCount;
                            } else {
                                int position3 = getPosition(viewFindReferenceChild);
                                z3 = b0Var2.d;
                                orientationHelper = b0Var2.a;
                                if (z3) {
                                    b0Var2.c = b0Var2.a.getTotalSpaceChange() + orientationHelper.getDecoratedEnd(viewFindReferenceChild);
                                } else {
                                    b0Var2.c = orientationHelper.getDecoratedStart(viewFindReferenceChild);
                                }
                                b0Var2.b = position3;
                                if (!state.isPreLayout()) {
                                    decoratedStart = this.mOrientationHelper.getDecoratedStart(viewFindReferenceChild);
                                    decoratedEnd = this.mOrientationHelper.getDecoratedEnd(viewFindReferenceChild);
                                    startAfterPadding = this.mOrientationHelper.getStartAfterPadding();
                                    endAfterPadding = this.mOrientationHelper.getEndAfterPadding();
                                    if (decoratedEnd <= startAfterPadding) {
                                        z4 = false;
                                    } else {
                                        z4 = false;
                                    }
                                    if (decoratedStart >= endAfterPadding) {
                                        z5 = false;
                                    } else {
                                        z5 = false;
                                    }
                                    if (z4) {
                                        if (b0Var2.d) {
                                            startAfterPadding = endAfterPadding;
                                        }
                                        b0Var2.c = startAfterPadding;
                                    } else {
                                        if (b0Var2.d) {
                                            startAfterPadding = endAfterPadding;
                                        }
                                        b0Var2.c = startAfterPadding;
                                    }
                                }
                            }
                        } else {
                            z = this.mLastStackFromEnd;
                            z2 = this.mStackFromEnd;
                            if (z == z2) {
                                b0Var2.a();
                                if (this.mStackFromEnd) {
                                    itemCount = state.getItemCount() - 1;
                                } else {
                                    itemCount = 0;
                                }
                                b0Var2.b = itemCount;
                            } else {
                                int position4 = getPosition(viewFindReferenceChild);
                                z3 = b0Var2.d;
                                orientationHelper = b0Var2.a;
                                if (z3) {
                                    b0Var2.c = b0Var2.a.getTotalSpaceChange() + orientationHelper.getDecoratedEnd(viewFindReferenceChild);
                                } else {
                                    b0Var2.c = orientationHelper.getDecoratedStart(viewFindReferenceChild);
                                }
                                b0Var2.b = position4;
                                if (!state.isPreLayout()) {
                                    decoratedStart = this.mOrientationHelper.getDecoratedStart(viewFindReferenceChild);
                                    decoratedEnd = this.mOrientationHelper.getDecoratedEnd(viewFindReferenceChild);
                                    startAfterPadding = this.mOrientationHelper.getStartAfterPadding();
                                    endAfterPadding = this.mOrientationHelper.getEndAfterPadding();
                                    if (decoratedEnd <= startAfterPadding) {
                                        z4 = false;
                                    } else {
                                        z4 = false;
                                    }
                                    if (decoratedStart >= endAfterPadding) {
                                        z5 = false;
                                    } else {
                                        z5 = false;
                                    }
                                    if (z4) {
                                        if (b0Var2.d) {
                                            startAfterPadding = endAfterPadding;
                                        }
                                        b0Var2.c = startAfterPadding;
                                    } else {
                                        if (b0Var2.d) {
                                            startAfterPadding = endAfterPadding;
                                        }
                                        b0Var2.c = startAfterPadding;
                                    }
                                }
                            }
                        }
                    } else {
                        z = this.mLastStackFromEnd;
                        z2 = this.mStackFromEnd;
                        if (z == z2) {
                            b0Var2.a();
                            if (this.mStackFromEnd) {
                                itemCount = state.getItemCount() - 1;
                            } else {
                                itemCount = 0;
                            }
                            b0Var2.b = itemCount;
                        } else {
                            int position5 = getPosition(viewFindReferenceChild);
                            z3 = b0Var2.d;
                            orientationHelper = b0Var2.a;
                            if (z3) {
                                b0Var2.c = b0Var2.a.getTotalSpaceChange() + orientationHelper.getDecoratedEnd(viewFindReferenceChild);
                            } else {
                                b0Var2.c = orientationHelper.getDecoratedStart(viewFindReferenceChild);
                            }
                            b0Var2.b = position5;
                            if (!state.isPreLayout()) {
                                decoratedStart = this.mOrientationHelper.getDecoratedStart(viewFindReferenceChild);
                                decoratedEnd = this.mOrientationHelper.getDecoratedEnd(viewFindReferenceChild);
                                startAfterPadding = this.mOrientationHelper.getStartAfterPadding();
                                endAfterPadding = this.mOrientationHelper.getEndAfterPadding();
                                if (decoratedEnd <= startAfterPadding) {
                                    z4 = false;
                                } else {
                                    z4 = false;
                                }
                                if (decoratedStart >= endAfterPadding) {
                                    z5 = false;
                                } else {
                                    z5 = false;
                                }
                                if (z4) {
                                    if (b0Var2.d) {
                                        startAfterPadding = endAfterPadding;
                                    }
                                    b0Var2.c = startAfterPadding;
                                } else {
                                    if (b0Var2.d) {
                                        startAfterPadding = endAfterPadding;
                                    }
                                    b0Var2.c = startAfterPadding;
                                }
                            }
                        }
                    }
                } else {
                    b0Var2.a();
                    if (this.mStackFromEnd) {
                        itemCount = state.getItemCount() - 1;
                    } else {
                        itemCount = 0;
                    }
                    b0Var2.b = itemCount;
                }
            } else {
                int i9 = this.mPendingScrollPosition;
                b0Var2.b = i9;
                fs0 fs0Var2 = this.mPendingSavedState;
                if (fs0Var2 != null && fs0Var2.a >= 0) {
                    boolean z7 = fs0Var2.c;
                    b0Var2.d = z7;
                    OrientationHelper orientationHelper2 = this.mOrientationHelper;
                    if (z7) {
                        b0Var2.c = orientationHelper2.getEndAfterPadding() - this.mPendingSavedState.b;
                    } else {
                        b0Var2.c = orientationHelper2.getStartAfterPadding() + this.mPendingSavedState.b;
                    }
                } else if (this.mPendingScrollPositionOffset == Integer.MIN_VALUE) {
                    View viewFindViewByPosition2 = findViewByPosition(i9);
                    if (viewFindViewByPosition2 == null) {
                        if (getChildCount() > 0) {
                            b0Var2.d = (this.mPendingScrollPosition < getPosition(getChildAt(0))) == this.mShouldReverseLayout;
                        }
                        b0Var2.a();
                    } else if (this.mOrientationHelper.getDecoratedMeasurement(viewFindViewByPosition2) > this.mOrientationHelper.getTotalSpace()) {
                        b0Var2.a();
                    } else {
                        int decoratedStart3 = this.mOrientationHelper.getDecoratedStart(viewFindViewByPosition2) - this.mOrientationHelper.getStartAfterPadding();
                        OrientationHelper orientationHelper3 = this.mOrientationHelper;
                        if (decoratedStart3 < 0) {
                            b0Var2.c = orientationHelper3.getStartAfterPadding();
                            b0Var2.d = false;
                        } else if (orientationHelper3.getEndAfterPadding() - this.mOrientationHelper.getDecoratedEnd(viewFindViewByPosition2) < 0) {
                            b0Var2.c = this.mOrientationHelper.getEndAfterPadding();
                            b0Var2.d = true;
                        } else {
                            boolean z8 = b0Var2.d;
                            OrientationHelper orientationHelper4 = this.mOrientationHelper;
                            b0Var2.c = z8 ? this.mOrientationHelper.getTotalSpaceChange() + orientationHelper4.getDecoratedEnd(viewFindViewByPosition2) : orientationHelper4.getDecoratedStart(viewFindViewByPosition2);
                        }
                    }
                } else {
                    boolean z9 = this.mShouldReverseLayout;
                    b0Var2.d = z9;
                    OrientationHelper orientationHelper5 = this.mOrientationHelper;
                    if (z9) {
                        b0Var2.c = orientationHelper5.getEndAfterPadding() - this.mPendingScrollPositionOffset;
                    } else {
                        b0Var2.c = orientationHelper5.getStartAfterPadding() + this.mPendingScrollPositionOffset;
                    }
                }
            }
            this.mAnchorInfo.e = true;
        } else if (focusedChild2 != null && (this.mOrientationHelper.getDecoratedStart(focusedChild2) >= this.mOrientationHelper.getEndAfterPadding() || this.mOrientationHelper.getDecoratedEnd(focusedChild2) <= this.mOrientationHelper.getStartAfterPadding())) {
            this.mAnchorInfo.b(getPosition(focusedChild2), focusedChild2);
        }
        c0 c0Var = this.mLayoutState;
        c0Var.f = c0Var.j >= 0 ? 1 : -1;
        int[] iArr = this.mReusableIntPair;
        iArr[0] = 0;
        iArr[1] = 0;
        calculateExtraLayoutSpace(state, iArr);
        int startAfterPadding2 = this.mOrientationHelper.getStartAfterPadding() + Math.max(0, this.mReusableIntPair[0]);
        int endPadding = this.mOrientationHelper.getEndPadding() + Math.max(0, this.mReusableIntPair[1]);
        if (state.isPreLayout() && (i6 = this.mPendingScrollPosition) != -1 && this.mPendingScrollPositionOffset != Integer.MIN_VALUE && (viewFindViewByPosition = findViewByPosition(i6)) != null) {
            boolean z10 = this.mShouldReverseLayout;
            OrientationHelper orientationHelper6 = this.mOrientationHelper;
            if (z10) {
                endAfterPadding2 = orientationHelper6.getEndAfterPadding() - this.mOrientationHelper.getDecoratedEnd(viewFindViewByPosition);
                decoratedStart2 = this.mPendingScrollPositionOffset;
            } else {
                decoratedStart2 = orientationHelper6.getDecoratedStart(viewFindViewByPosition) - this.mOrientationHelper.getStartAfterPadding();
                endAfterPadding2 = this.mPendingScrollPositionOffset;
            }
            int i10 = endAfterPadding2 - decoratedStart2;
            if (i10 > 0) {
                startAfterPadding2 += i10;
            } else {
                endPadding -= i10;
            }
        }
        b0 b0Var3 = this.mAnchorInfo;
        boolean z11 = b0Var3.d;
        boolean z12 = this.mShouldReverseLayout;
        if (!z11 ? !z12 : z12) {
            i8 = 1;
        }
        onAnchorReady(recycler, state, b0Var3, i8);
        detachAndScrapAttachedViews(recycler);
        this.mLayoutState.l = resolveIsInfinite();
        c0 c0Var2 = this.mLayoutState;
        state.isPreLayout();
        c0Var2.getClass();
        this.mLayoutState.i = 0;
        b0 b0Var4 = this.mAnchorInfo;
        boolean z13 = b0Var4.d;
        int i11 = b0Var4.b;
        if (z13) {
            q(i11, b0Var4.c);
            c0 c0Var3 = this.mLayoutState;
            c0Var3.h = startAfterPadding2;
            fill(recycler, c0Var3, state, false);
            c0 c0Var4 = this.mLayoutState;
            i3 = c0Var4.b;
            int i12 = c0Var4.d;
            int i13 = c0Var4.c;
            if (i13 > 0) {
                endPadding += i13;
            }
            b0 b0Var5 = this.mAnchorInfo;
            p(b0Var5.b, b0Var5.c);
            c0 c0Var5 = this.mLayoutState;
            c0Var5.h = endPadding;
            c0Var5.d += c0Var5.e;
            fill(recycler, c0Var5, state, false);
            c0 c0Var6 = this.mLayoutState;
            i2 = c0Var6.b;
            int i14 = c0Var6.c;
            if (i14 > 0) {
                q(i12, i3);
                c0 c0Var7 = this.mLayoutState;
                c0Var7.h = i14;
                fill(recycler, c0Var7, state, false);
                i3 = this.mLayoutState.b;
            }
        } else {
            p(i11, b0Var4.c);
            c0 c0Var8 = this.mLayoutState;
            c0Var8.h = endPadding;
            fill(recycler, c0Var8, state, false);
            c0 c0Var9 = this.mLayoutState;
            i2 = c0Var9.b;
            int i15 = c0Var9.d;
            int i16 = c0Var9.c;
            if (i16 > 0) {
                startAfterPadding2 += i16;
            }
            b0 b0Var6 = this.mAnchorInfo;
            q(b0Var6.b, b0Var6.c);
            c0 c0Var10 = this.mLayoutState;
            c0Var10.h = startAfterPadding2;
            c0Var10.d += c0Var10.e;
            fill(recycler, c0Var10, state, false);
            c0 c0Var11 = this.mLayoutState;
            int i17 = c0Var11.b;
            int i18 = c0Var11.c;
            if (i18 > 0) {
                p(i15, i2);
                c0 c0Var12 = this.mLayoutState;
                c0Var12.h = i18;
                fill(recycler, c0Var12, state, false);
                i2 = this.mLayoutState.b;
            }
            i3 = i17;
        }
        if (getChildCount() > 0) {
            if (this.mShouldReverseLayout ^ this.mStackFromEnd) {
                int iG2 = g(i2, recycler, state, true);
                i4 = i3 + iG2;
                i5 = i2 + iG2;
                iG = h(i4, recycler, state, false);
            } else {
                int iH = h(i3, recycler, state, true);
                i4 = i3 + iH;
                i5 = i2 + iH;
                iG = g(i5, recycler, state, false);
            }
            i3 = i4 + iG;
            i2 = i5 + iG;
        }
        if (state.willRunPredictiveAnimations() && getChildCount() != 0 && !state.isPreLayout() && supportsPredictiveItemAnimations()) {
            List<RecyclerView.ViewHolder> scrapList = recycler.getScrapList();
            int size = scrapList.size();
            int position6 = getPosition(getChildAt(0));
            int i19 = 0;
            int decoratedMeasurement = 0;
            int decoratedMeasurement2 = 0;
            while (i19 < size) {
                RecyclerView.ViewHolder viewHolder = scrapList.get(i19);
                if (!viewHolder.isRemoved()) {
                    boolean z14 = viewHolder.getLayoutPosition() < position6 ? z6 : false;
                    boolean z15 = this.mShouldReverseLayout;
                    OrientationHelper orientationHelper7 = this.mOrientationHelper;
                    View view = viewHolder.itemView;
                    if (z14 != z15) {
                        decoratedMeasurement += orientationHelper7.getDecoratedMeasurement(view);
                    } else {
                        decoratedMeasurement2 += orientationHelper7.getDecoratedMeasurement(view);
                    }
                }
                i19++;
                z6 = true;
            }
            this.mLayoutState.k = scrapList;
            if (decoratedMeasurement > 0) {
                q(getPosition(j()), i3);
                c0 c0Var13 = this.mLayoutState;
                c0Var13.h = decoratedMeasurement;
                c0Var13.c = 0;
                c0Var13.a(null);
                fill(recycler, this.mLayoutState, state, false);
            }
            if (decoratedMeasurement2 > 0) {
                p(getPosition(i()), i2);
                c0 c0Var14 = this.mLayoutState;
                c0Var14.h = decoratedMeasurement2;
                c0Var14.c = 0;
                c0Var14.a(null);
                fill(recycler, this.mLayoutState, state, false);
            }
            this.mLayoutState.k = null;
        }
        if (state.isPreLayout()) {
            this.mAnchorInfo.c();
        } else {
            this.mOrientationHelper.onLayoutComplete();
        }
        this.mLastStackFromEnd = this.mStackFromEnd;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void onLayoutCompleted(RecyclerView.State state) {
        super.onLayoutCompleted(state);
        this.mPendingSavedState = null;
        this.mPendingScrollPosition = -1;
        this.mPendingScrollPositionOffset = Integer.MIN_VALUE;
        this.mAnchorInfo.c();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void onRestoreInstanceState(Parcelable parcelable) {
        if (parcelable instanceof fs0) {
            fs0 fs0Var = (fs0) parcelable;
            this.mPendingSavedState = fs0Var;
            if (this.mPendingScrollPosition != -1) {
                fs0Var.a = -1;
            }
            requestLayout();
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public Parcelable onSaveInstanceState() {
        fs0 fs0Var = this.mPendingSavedState;
        if (fs0Var != null) {
            fs0 fs0Var2 = new fs0();
            fs0Var2.a = fs0Var.a;
            fs0Var2.b = fs0Var.b;
            fs0Var2.c = fs0Var.c;
            return fs0Var2;
        }
        fs0 fs0Var3 = new fs0();
        if (getChildCount() <= 0) {
            fs0Var3.a = -1;
            return fs0Var3;
        }
        ensureLayoutState();
        boolean z = this.mLastStackFromEnd ^ this.mShouldReverseLayout;
        fs0Var3.c = z;
        if (z) {
            View viewI = i();
            fs0Var3.b = this.mOrientationHelper.getEndAfterPadding() - this.mOrientationHelper.getDecoratedEnd(viewI);
            fs0Var3.a = getPosition(viewI);
            return fs0Var3;
        }
        View viewJ = j();
        fs0Var3.a = getPosition(viewJ);
        fs0Var3.b = this.mOrientationHelper.getDecoratedStart(viewJ) - this.mOrientationHelper.getStartAfterPadding();
        return fs0Var3;
    }

    public final void p(int i, int i2) {
        this.mLayoutState.c = this.mOrientationHelper.getEndAfterPadding() - i2;
        c0 c0Var = this.mLayoutState;
        c0Var.e = this.mShouldReverseLayout ? -1 : 1;
        c0Var.d = i;
        c0Var.f = 1;
        c0Var.b = i2;
        c0Var.g = Integer.MIN_VALUE;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public boolean performAccessibilityAction(int i, Bundle bundle) {
        int iMin;
        if (super.performAccessibilityAction(i, bundle)) {
            return true;
        }
        if (i == 16908343 && bundle != null) {
            if (this.mOrientation == 1) {
                int i2 = bundle.getInt(AccessibilityNodeInfoCompat.ACTION_ARGUMENT_ROW_INT, -1);
                if (i2 < 0) {
                    return false;
                }
                RecyclerView recyclerView = this.mRecyclerView;
                iMin = Math.min(i2, getRowCountForAccessibility(recyclerView.mRecycler, recyclerView.mState) - 1);
            } else {
                int i3 = bundle.getInt(AccessibilityNodeInfoCompat.ACTION_ARGUMENT_COLUMN_INT, -1);
                if (i3 < 0) {
                    return false;
                }
                RecyclerView recyclerView2 = this.mRecyclerView;
                iMin = Math.min(i3, getColumnCountForAccessibility(recyclerView2.mRecycler, recyclerView2.mState) - 1);
            }
            if (iMin >= 0) {
                scrollToPositionWithOffset(iMin, 0);
                return true;
            }
        }
        return false;
    }

    @Override // defpackage.vm0
    public void prepareForDrop(View view, View view2, int i, int i2) {
        assertNotInLayoutOrScroll("Cannot drop a view during a scroll or layout calculation");
        ensureLayoutState();
        n();
        int position = getPosition(view);
        int position2 = getPosition(view2);
        byte b = position < position2 ? (byte) 1 : (byte) -1;
        if (this.mShouldReverseLayout) {
            OrientationHelper orientationHelper = this.mOrientationHelper;
            if (b == 1) {
                scrollToPositionWithOffset(position2, orientationHelper.getEndAfterPadding() - (this.mOrientationHelper.getDecoratedMeasurement(view) + this.mOrientationHelper.getDecoratedStart(view2)));
                return;
            } else {
                scrollToPositionWithOffset(position2, orientationHelper.getEndAfterPadding() - this.mOrientationHelper.getDecoratedEnd(view2));
                return;
            }
        }
        OrientationHelper orientationHelper2 = this.mOrientationHelper;
        if (b == -1) {
            scrollToPositionWithOffset(position2, orientationHelper2.getDecoratedStart(view2));
        } else {
            scrollToPositionWithOffset(position2, orientationHelper2.getDecoratedEnd(view2) - this.mOrientationHelper.getDecoratedMeasurement(view));
        }
    }

    public final void q(int i, int i2) {
        this.mLayoutState.c = i2 - this.mOrientationHelper.getStartAfterPadding();
        c0 c0Var = this.mLayoutState;
        c0Var.d = i;
        c0Var.e = this.mShouldReverseLayout ? 1 : -1;
        c0Var.f = -1;
        c0Var.b = i2;
        c0Var.g = Integer.MIN_VALUE;
    }

    public boolean resolveIsInfinite() {
        return this.mOrientationHelper.getMode() == 0 && this.mOrientationHelper.getEnd() == 0;
    }

    public int scrollBy(int i, RecyclerView.Recycler recycler, RecyclerView.State state) {
        if (getChildCount() == 0 || i == 0) {
            return 0;
        }
        ensureLayoutState();
        this.mLayoutState.a = true;
        int i2 = i > 0 ? 1 : -1;
        int iAbs = Math.abs(i);
        o(i2, iAbs, true, state);
        c0 c0Var = this.mLayoutState;
        int iFill = fill(recycler, c0Var, state, false) + c0Var.g;
        if (iFill < 0) {
            return 0;
        }
        if (iAbs > iFill) {
            i = i2 * iFill;
        }
        this.mOrientationHelper.offsetChildren(-i);
        this.mLayoutState.j = i;
        return i;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public int scrollHorizontallyBy(int i, RecyclerView.Recycler recycler, RecyclerView.State state) {
        if (this.mOrientation == 1) {
            return 0;
        }
        return scrollBy(i, recycler, state);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void scrollToPosition(int i) {
        this.mPendingScrollPosition = i;
        this.mPendingScrollPositionOffset = Integer.MIN_VALUE;
        fs0 fs0Var = this.mPendingSavedState;
        if (fs0Var != null) {
            fs0Var.a = -1;
        }
        requestLayout();
    }

    public void scrollToPositionWithOffset(int i, int i2) {
        this.mPendingScrollPosition = i;
        this.mPendingScrollPositionOffset = i2;
        fs0 fs0Var = this.mPendingSavedState;
        if (fs0Var != null) {
            fs0Var.a = -1;
        }
        requestLayout();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public int scrollVerticallyBy(int i, RecyclerView.Recycler recycler, RecyclerView.State state) {
        if (this.mOrientation == 0) {
            return 0;
        }
        return scrollBy(i, recycler, state);
    }

    public void setInitialPrefetchItemCount(int i) {
        this.mInitialPrefetchItemCount = i;
    }

    public void setOrientation(int i) {
        if (i != 0 && i != 1) {
            jj1.h(b2.j(i, "invalid orientation:"));
            return;
        }
        assertNotInLayoutOrScroll(null);
        if (i != this.mOrientation || this.mOrientationHelper == null) {
            OrientationHelper orientationHelperCreateOrientationHelper = OrientationHelper.createOrientationHelper(this, i);
            this.mOrientationHelper = orientationHelperCreateOrientationHelper;
            this.mAnchorInfo.a = orientationHelperCreateOrientationHelper;
            this.mOrientation = i;
            requestLayout();
        }
    }

    public void setRecycleChildrenOnDetach(boolean z) {
        this.mRecycleChildrenOnDetach = z;
    }

    public void setReverseLayout(boolean z) {
        assertNotInLayoutOrScroll(null);
        if (z == this.mReverseLayout) {
            return;
        }
        this.mReverseLayout = z;
        requestLayout();
    }

    public void setSmoothScrollbarEnabled(boolean z) {
        this.mSmoothScrollbarEnabled = z;
    }

    public void setStackFromEnd(boolean z) {
        assertNotInLayoutOrScroll(null);
        if (this.mStackFromEnd == z) {
            return;
        }
        this.mStackFromEnd = z;
        requestLayout();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public boolean shouldMeasureTwice() {
        return (getHeightMode() == 1073741824 || getWidthMode() == 1073741824 || !hasFlexibleChildInBothOrientations()) ? false : true;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public void smoothScrollToPosition(RecyclerView recyclerView, RecyclerView.State state, int i) {
        LinearSmoothScroller linearSmoothScroller = new LinearSmoothScroller(recyclerView.getContext());
        linearSmoothScroller.setTargetPosition(i);
        startSmoothScroll(linearSmoothScroller);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public boolean supportsPredictiveItemAnimations() {
        return this.mPendingSavedState == null && this.mLastStackFromEnd == this.mStackFromEnd;
    }

    public void validateChildOrder() {
        Log.d(TAG, "validating child count " + getChildCount());
        if (getChildCount() < 1) {
            return;
        }
        int position = getPosition(getChildAt(0));
        int decoratedStart = this.mOrientationHelper.getDecoratedStart(getChildAt(0));
        if (this.mShouldReverseLayout) {
            for (int i = 1; i < getChildCount(); i++) {
                View childAt = getChildAt(i);
                int position2 = getPosition(childAt);
                int decoratedStart2 = this.mOrientationHelper.getDecoratedStart(childAt);
                if (position2 < position) {
                    k();
                    StringBuilder sb = new StringBuilder("detected invalid position. loc invalid? ");
                    sb.append(decoratedStart2 < decoratedStart);
                    throw new RuntimeException(sb.toString());
                }
                if (decoratedStart2 > decoratedStart) {
                    k();
                    t31.b("detected invalid location");
                    return;
                }
            }
            return;
        }
        for (int i2 = 1; i2 < getChildCount(); i2++) {
            View childAt2 = getChildAt(i2);
            int position3 = getPosition(childAt2);
            int decoratedStart3 = this.mOrientationHelper.getDecoratedStart(childAt2);
            if (position3 < position) {
                k();
                StringBuilder sb2 = new StringBuilder("detected invalid position. loc invalid? ");
                sb2.append(decoratedStart3 < decoratedStart);
                throw new RuntimeException(sb2.toString());
            }
            if (decoratedStart3 < decoratedStart) {
                k();
                t31.b("detected invalid location");
                return;
            }
        }
    }

    public LinearLayoutManager(Context context, int i, boolean z) {
        this.mOrientation = 1;
        this.mReverseLayout = false;
        this.mShouldReverseLayout = false;
        this.mStackFromEnd = false;
        this.mSmoothScrollbarEnabled = true;
        this.mPendingScrollPosition = -1;
        this.mPendingScrollPositionOffset = Integer.MIN_VALUE;
        this.mPendingSavedState = null;
        this.mAnchorInfo = new b0();
        this.mLayoutChunkResult = new es0();
        this.mInitialPrefetchItemCount = 2;
        this.mReusableIntPair = new int[2];
        setOrientation(i);
        setReverseLayout(z);
    }

    public LinearLayoutManager(Context context) {
        this(context, 1, false);
    }

    public void onAnchorReady(RecyclerView.Recycler recycler, RecyclerView.State state, b0 b0Var, int i) {
    }
}
