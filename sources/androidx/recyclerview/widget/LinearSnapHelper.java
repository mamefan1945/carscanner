package androidx.recyclerview.widget;

import android.graphics.PointF;
import android.view.View;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LinearSnapHelper extends SnapHelper {
    private static final float INVALID_DISTANCE = 1.0f;
    private OrientationHelper mHorizontalHelper;
    private OrientationHelper mVerticalHelper;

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

    public final int a(RecyclerView.LayoutManager layoutManager, OrientationHelper orientationHelper, int i, int i2) {
        int[] iArrCalculateScrollDistance = calculateScrollDistance(i, i2);
        int childCount = layoutManager.getChildCount();
        float f = 1.0f;
        if (childCount != 0) {
            View view = null;
            int i3 = Integer.MIN_VALUE;
            int i4 = Integer.MAX_VALUE;
            View view2 = null;
            for (int i5 = 0; i5 < childCount; i5++) {
                View childAt = layoutManager.getChildAt(i5);
                int position = layoutManager.getPosition(childAt);
                if (position != -1) {
                    if (position < i4) {
                        view = childAt;
                        i4 = position;
                    }
                    if (position > i3) {
                        view2 = childAt;
                        i3 = position;
                    }
                }
            }
            if (view != null && view2 != null) {
                int iMax = Math.max(orientationHelper.getDecoratedEnd(view), orientationHelper.getDecoratedEnd(view2)) - Math.min(orientationHelper.getDecoratedStart(view), orientationHelper.getDecoratedStart(view2));
                if (iMax != 0) {
                    f = (iMax * 1.0f) / ((i3 - i4) + 1);
                }
            }
        }
        if (f <= qf.HUE_RED) {
            return 0;
        }
        return Math.round((Math.abs(iArrCalculateScrollDistance[0]) > Math.abs(iArrCalculateScrollDistance[1]) ? iArrCalculateScrollDistance[0] : iArrCalculateScrollDistance[1]) / f);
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
            iArr[0] = ((orientationHelperCreateHorizontalHelper.getDecoratedMeasurement(view) / 2) + orientationHelperCreateHorizontalHelper.getDecoratedStart(view)) - ((orientationHelperCreateHorizontalHelper.getTotalSpace() / 2) + orientationHelperCreateHorizontalHelper.getStartAfterPadding());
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
        iArr[1] = ((orientationHelperCreateVerticalHelper.getDecoratedMeasurement(view) / 2) + orientationHelperCreateVerticalHelper.getDecoratedStart(view)) - ((orientationHelperCreateVerticalHelper.getTotalSpace() / 2) + orientationHelperCreateVerticalHelper.getStartAfterPadding());
        return iArr;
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
        int itemCount;
        View viewFindSnapView;
        int position;
        int i3;
        PointF pointFComputeScrollVectorForPosition;
        int iA;
        int iA2;
        if ((layoutManager instanceof u0) && (itemCount = layoutManager.getItemCount()) != 0 && (viewFindSnapView = findSnapView(layoutManager)) != null && (position = layoutManager.getPosition(viewFindSnapView)) != -1 && (pointFComputeScrollVectorForPosition = ((u0) layoutManager).computeScrollVectorForPosition((i3 = itemCount - 1))) != null) {
            if (layoutManager.canScrollHorizontally()) {
                OrientationHelper orientationHelperCreateHorizontalHelper = this.mHorizontalHelper;
                if (orientationHelperCreateHorizontalHelper == null || orientationHelperCreateHorizontalHelper.mLayoutManager != layoutManager) {
                    orientationHelperCreateHorizontalHelper = OrientationHelper.createHorizontalHelper(layoutManager);
                    this.mHorizontalHelper = orientationHelperCreateHorizontalHelper;
                }
                iA = a(layoutManager, orientationHelperCreateHorizontalHelper, i, 0);
                if (pointFComputeScrollVectorForPosition.x < qf.HUE_RED) {
                    iA = -iA;
                }
            } else {
                iA = 0;
            }
            if (layoutManager.canScrollVertically()) {
                OrientationHelper orientationHelperCreateVerticalHelper = this.mVerticalHelper;
                if (orientationHelperCreateVerticalHelper == null || orientationHelperCreateVerticalHelper.mLayoutManager != layoutManager) {
                    orientationHelperCreateVerticalHelper = OrientationHelper.createVerticalHelper(layoutManager);
                    this.mVerticalHelper = orientationHelperCreateVerticalHelper;
                }
                iA2 = a(layoutManager, orientationHelperCreateVerticalHelper, 0, i2);
                if (pointFComputeScrollVectorForPosition.y < qf.HUE_RED) {
                    iA2 = -iA2;
                }
            } else {
                iA2 = 0;
            }
            if (layoutManager.canScrollVertically()) {
                iA = iA2;
            }
            if (iA != 0) {
                int i4 = position + iA;
                int i5 = i4 >= 0 ? i4 : 0;
                return i5 >= itemCount ? i3 : i5;
            }
        }
        return -1;
    }
}
