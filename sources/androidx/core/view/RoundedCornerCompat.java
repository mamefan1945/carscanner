package androidx.core.view;

import android.graphics.Point;
import android.view.RoundedCorner;
import defpackage.b2;
import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RoundedCornerCompat {
    public static final int POSITION_BOTTOM_LEFT = 3;
    public static final int POSITION_BOTTOM_RIGHT = 2;
    public static final int POSITION_TOP_LEFT = 0;
    public static final int POSITION_TOP_RIGHT = 1;
    public final int a;
    public final int b;
    public final Point c;

    public RoundedCornerCompat(int i, int i2, int i3, int i4) {
        this.a = i;
        this.b = i2;
        this.c = new Point(i3, i4);
    }

    public static int a(int i) {
        if (i == 0) {
            return 0;
        }
        int i2 = 1;
        if (i != 1) {
            i2 = 2;
            if (i != 2) {
                if (i == 3) {
                    return 3;
                }
                jj1.h(b2.j(i, "Invalid position: "));
                return 0;
            }
        }
        return i2;
    }

    public static RoundedCornerCompat b(RoundedCorner roundedCorner) {
        int i;
        if (roundedCorner == null) {
            return null;
        }
        int position = roundedCorner.getPosition();
        if (position != 0) {
            i = 1;
            if (position != 1) {
                i = 2;
                if (position != 2) {
                    i = 3;
                    if (position != 3) {
                        jj1.h(b2.j(position, "Invalid position: "));
                        return null;
                    }
                }
            }
        } else {
            i = 0;
        }
        return new RoundedCornerCompat(i, roundedCorner.getRadius(), roundedCorner.getCenter());
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (obj instanceof RoundedCornerCompat) {
            RoundedCornerCompat roundedCornerCompat = (RoundedCornerCompat) obj;
            if (this.a == roundedCornerCompat.a && this.b == roundedCornerCompat.b && this.c.equals(roundedCornerCompat.c)) {
                return true;
            }
        }
        return false;
    }

    public Point getCenter() {
        return new Point(this.c);
    }

    public int getCenterX() {
        return this.c.x;
    }

    public int getCenterY() {
        return this.c.y;
    }

    public int getPosition() {
        return this.a;
    }

    public int getRadius() {
        return this.b;
    }

    public final int hashCode() {
        return this.c.hashCode() + (((this.a * 31) + this.b) * 31);
    }

    public final String toString() {
        String str;
        StringBuilder sb = new StringBuilder("RoundedCornerCompat{position=");
        int i = this.a;
        if (i == 0) {
            str = "TopLeft";
        } else if (i == 1) {
            str = "TopRight";
        } else if (i != 2) {
            str = i != 3 ? "Invalid" : "BottomLeft";
        } else {
            str = "BottomRight";
        }
        sb.append(str);
        sb.append(", radius=");
        sb.append(this.b);
        sb.append(", center=");
        sb.append(this.c);
        sb.append('}');
        return sb.toString();
    }

    private RoundedCornerCompat(int i, int i2, Point point) {
        this(i, i2, point.x, point.y);
    }
}
