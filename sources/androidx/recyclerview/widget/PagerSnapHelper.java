package androidx.recyclerview.widget;

import android.graphics.PointF;
import android.view.View;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PagerSnapHelper extends SnapHelper {
    private static final int MAX_SCROLL_ON_FLING_DURATION = 100;
    private OrientationHelper mHorizontalHelper;
    private OrientationHelper mVerticalHelper;

    public static int a(View view, OrientationHelper orientationHelper) {
        return ((orientationHelper.getDecoratedMeasurement(view) / 2) + orientationHelper.getDecoratedStart(view)) - ((orientationHelper.getTotalSpace() / 2) + orientationHelper.getStartAfterPadding());
    }

    public static View b(RecyclerView.LayoutManager layoutManager, OrientationHelper orientationHelper) {
        int childCount = layoutManager.getChildCount();
        View view = null;
        if (childCount == 0) {
            return null;
        }
        int totalSpace = (orientationHelper.getTotalSpace() / 2) + orientationHelper.getStartAfterPadding();
        int i = Integer.MAX_VALUE;
        for (int i2 = 0; i2 < childCount; i2++) {
            View childAt = layoutManager.getChildAt(i2);
            int iAbs = Math.abs(((orientationHelper.getDecoratedMeasurement(childAt) / 2) + orientationHelper.getDecoratedStart(childAt)) - totalSpace);
            if (iAbs < i) {
                view = childAt;
                i = iAbs;
            }
        }
        return view;
    }

    @Override // androidx.recyclerview.widget.SnapHelper
    public int[] calculateDistanceToFinalSnap(RecyclerView.LayoutManager layoutManager, View view) {
        int[] iArr = new int[2];
        if (layoutManager.canScrollHorizontally()) {
            OrientationHelper orientationHelperCreateHorizontalHelper = this.mHorizontalHelper;
            if (orientationHelperCreateHorizontalHelper == null || orientationHelperCreateHorizontalHelper.mLayoutManager != layoutManager) {
                orientationHelperCreateHorizontalHelper = OrientationHelper.createHorizontalHelper(layoutManager);
                this.mHorizontalHelper = orientationHelperCreateHorizontalHelper;
            }
            iArr[0] = a(view, orientationHelperCreateHorizontalHelper);
        } else {
            iArr[0] = 0;
        }
        if (!layoutManager.canScrollVertically()) {
            iArr[1] = 0;
            return iArr;
        }
        OrientationHelper orientationHelperCreateVerticalHelper = this.mVerticalHelper;
        if (orientationHelperCreateVerticalHelper == null || orientationHelperCreateVerticalHelper.mLayoutManager != layoutManager) {
            orientationHelperCreateVerticalHelper = OrientationHelper.createVerticalHelper(layoutManager);
            this.mVerticalHelper = orientationHelperCreateVerticalHelper;
        }
        iArr[1] = a(view, orientationHelperCreateVerticalHelper);
        return iArr;
    }

    @Override // androidx.recyclerview.widget.SnapHelper
    public RecyclerView.SmoothScroller createScroller(RecyclerView.LayoutManager layoutManager) {
        if (layoutManager instanceof u0) {
            return new f0(this, this.mRecyclerView.getContext());
        }
        return null;
    }

    @Override // androidx.recyclerview.widget.SnapHelper
    public View findSnapView(RecyclerView.LayoutManager layoutManager) {
        if (layoutManager.canScrollVertically()) {
            OrientationHelper orientationHelperCreateVerticalHelper = this.mVerticalHelper;
            if (orientationHelperCreateVerticalHelper == null || orientationHelperCreateVerticalHelper.mLayoutManager != layoutManager) {
                orientationHelperCreateVerticalHelper = OrientationHelper.createVerticalHelper(layoutManager);
                this.mVerticalHelper = orientationHelperCreateVerticalHelper;
            }
            return b(layoutManager, orientationHelperCreateVerticalHelper);
        }
        if (!layoutManager.canScrollHorizontally()) {
            return null;
        }
        OrientationHelper orientationHelperCreateHorizontalHelper = this.mHorizontalHelper;
        if (orientationHelperCreateHorizontalHelper == null || orientationHelperCreateHorizontalHelper.mLayoutManager != layoutManager) {
            orientationHelperCreateHorizontalHelper = OrientationHelper.createHorizontalHelper(layoutManager);
            this.mHorizontalHelper = orientationHelperCreateHorizontalHelper;
        }
        return b(layoutManager, orientationHelperCreateHorizontalHelper);
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // androidx.recyclerview.widget.SnapHelper
    public int findTargetSnapPosition(RecyclerView.LayoutManager layoutManager, int i, int i2) {
        OrientationHelper orientationHelperCreateHorizontalHelper;
        PointF pointFComputeScrollVectorForPosition;
        int itemCount = layoutManager.getItemCount();
        if (itemCount != 0) {
            View view = null;
            if (layoutManager.canScrollVertically()) {
                orientationHelperCreateHorizontalHelper = this.mVerticalHelper;
                if (orientationHelperCreateHorizontalHelper == null || orientationHelperCreateHorizontalHelper.mLayoutManager != layoutManager) {
                    orientationHelperCreateHorizontalHelper = OrientationHelper.createVerticalHelper(layoutManager);
                    this.mVerticalHelper = orientationHelperCreateHorizontalHelper;
                }
            } else if (layoutManager.canScrollHorizontally()) {
                orientationHelperCreateHorizontalHelper = this.mHorizontalHelper;
                if (orientationHelperCreateHorizontalHelper == null || orientationHelperCreateHorizontalHelper.mLayoutManager != layoutManager) {
                    orientationHelperCreateHorizontalHelper = OrientationHelper.createHorizontalHelper(layoutManager);
                    this.mHorizontalHelper = orientationHelperCreateHorizontalHelper;
                }
            } else {
                orientationHelperCreateHorizontalHelper = null;
            }
            if (orientationHelperCreateHorizontalHelper != null) {
                int childCount = layoutManager.getChildCount();
                boolean z = false;
                int i3 = Integer.MAX_VALUE;
                int i4 = Integer.MIN_VALUE;
                View view2 = null;
                for (int i5 = 0; i5 < childCount; i5++) {
                    View childAt = layoutManager.getChildAt(i5);
                    if (childAt != null) {
                        int iA = a(childAt, orientationHelperCreateHorizontalHelper);
                        if (iA <= 0 && iA > i4) {
                            view2 = childAt;
                            i4 = iA;
                        }
                        if (iA >= 0 && iA < i3) {
                            view = childAt;
                            i3 = iA;
                        }
                    }
                }
                boolean z2 = !layoutManager.canScrollHorizontally() ? i2 <= 0 : i <= 0;
                if (z2 && view != null) {
                    return layoutManager.getPosition(view);
                }
                if (!z2 && view2 != null) {
                    return layoutManager.getPosition(view2);
                }
                if (z2) {
                    view = view2;
                }
                if (view != null) {
                    int position = layoutManager.getPosition(view);
                    int itemCount2 = layoutManager.getItemCount();
                    if ((layoutManager instanceof u0) && (pointFComputeScrollVectorForPosition = ((u0) layoutManager).computeScrollVectorForPosition(itemCount2 - 1)) != null && (pointFComputeScrollVectorForPosition.x < qf.HUE_RED || pointFComputeScrollVectorForPosition.y < qf.HUE_RED)) {
                        z = true;
                    }
                    int i6 = position + (z == z2 ? -1 : 1);
                    if (i6 >= 0 && i6 < itemCount) {
                        return i6;
                    }
                }
            }
        }
        return -1;
    }
}
