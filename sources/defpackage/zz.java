package defpackage;

import android.graphics.Matrix;
import android.graphics.Path;
import android.view.DisplayShape;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zz implements yz {
    public final String a;
    public final float b;
    public final int c;
    public final int d;
    public Path e;

    public zz(String str, float f, int i, int i2) {
        this.a = str;
        this.c = i;
        this.d = i2;
        this.b = f;
    }

    @Override // defpackage.yz
    public final DisplayShape a() {
        return null;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof zz)) {
            return false;
        }
        zz zzVar = (zz) obj;
        return Objects.equals(this.a, zzVar.a) && this.c == zzVar.c && this.d == zzVar.d && this.b == zzVar.b;
    }

    @Override // defpackage.yz
    public final Path getPath() {
        Path path = this.e;
        if (path != null) {
            return path;
        }
        String str = this.a;
        if (str == null || str.isEmpty()) {
            return new Path();
        }
        try {
            Path pathD = sa1.d(str);
            if (!pathD.isEmpty()) {
                Matrix matrix = new Matrix();
                float f = this.b;
                if (f != 1.0f) {
                    matrix.preScale(f, f);
                }
                pathD.transform(matrix);
            }
            this.e = pathD;
            return pathD;
        } catch (RuntimeException e) {
            throw new IllegalArgumentException("Failed to parse DisplayShapeCompat path data: ".concat(str), e);
        }
    }

    public final int hashCode() {
        return Objects.hash(this.a, Integer.valueOf(this.c), Integer.valueOf(this.d), Float.valueOf(this.b), 0, 0, 0, Float.valueOf(1.0f));
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("DisplayShapeCompat{ spec=");
        String str = this.a;
        sb.append(str != null ? Integer.valueOf(str.hashCode()) : "null");
        sb.append(" displayWidth=");
        sb.append(this.c);
        sb.append(" displayHeight=");
        sb.append(this.d);
        sb.append(" physicalPixelDisplaySizeRatio=");
        sb.append(this.b);
        sb.append(" rotation=0 offsetX=0 offsetY=0 scale=1.0}");
        return sb.toString();
    }
}
