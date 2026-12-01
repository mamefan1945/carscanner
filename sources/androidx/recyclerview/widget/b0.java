package androidx.recyclerview.widget;

import android.view.View;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b0 {
    public OrientationHelper a;
    public int b;
    public int c;
    public boolean d;
    public boolean e;

    public b0() {
        c();
    }

    public final void a() {
        boolean z = this.d;
        OrientationHelper orientationHelper = this.a;
        this.c = z ? orientationHelper.getEndAfterPadding() : orientationHelper.getStartAfterPadding();
    }

    public final void b(int i, View view) {
        int totalSpaceChange = this.a.getTotalSpaceChange();
        if (totalSpaceChange >= 0) {
            boolean z = this.d;
            OrientationHelper orientationHelper = this.a;
            if (z) {
                this.c = this.a.getTotalSpaceChange() + orientationHelper.getDecoratedEnd(view);
            } else {
                this.c = orientationHelper.getDecoratedStart(view);
            }
            this.b = i;
            return;
        }
        this.b = i;
        boolean z2 = this.d;
        OrientationHelper orientationHelper2 = this.a;
        if (!z2) {
            int decoratedStart = orientationHelper2.getDecoratedStart(view);
            int startAfterPadding = decoratedStart - this.a.getStartAfterPadding();
            this.c = decoratedStart;
            if (startAfterPadding > 0) {
                int endAfterPadding = (this.a.getEndAfterPadding() - Math.min(0, (this.a.getEndAfterPadding() - totalSpaceChange) - this.a.getDecoratedEnd(view))) - (this.a.getDecoratedMeasurement(view) + decoratedStart);
                if (endAfterPadding < 0) {
                    this.c -= Math.min(startAfterPadding, -endAfterPadding);
                    return;
                }
                return;
            }
            return;
        }
        int endAfterPadding2 = (orientationHelper2.getEndAfterPadding() - totalSpaceChange) - this.a.getDecoratedEnd(view);
        this.c = this.a.getEndAfterPadding() - endAfterPadding2;
        if (endAfterPadding2 > 0) {
            int decoratedMeasurement = this.c - this.a.getDecoratedMeasurement(view);
            int startAfterPadding2 = this.a.getStartAfterPadding();
            int iMin = decoratedMeasurement - (Math.min(this.a.getDecoratedStart(view) - startAfterPadding2, 0) + startAfterPadding2);
            if (iMin < 0) {
                this.c = Math.min(endAfterPadding2, -iMin) + this.c;
            }
        }
    }

    public final void c() {
        this.b = -1;
        this.c = Integer.MIN_VALUE;
        this.d = false;
        this.e = false;
    }

    public final String toString() {
        return "AnchorInfo{mPosition=" + this.b + ", mCoordinate=" + this.c + ", mLayoutFromEnd=" + this.d + ", mValid=" + this.e + '}';
    }
}
