package androidx.constraintlayout.core.dsl;

import androidx.constraintlayout.core.motion.utils.TypedValues;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KeyPositions extends Keys {
    public final String[] a;
    public int[] d;
    public String b = null;
    public Type c = null;
    public float[] e = null;
    public float[] f = null;
    public float[] g = null;
    public float[] h = null;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Type {
        public static final Type CARTESIAN;
        public static final Type PATH;
        public static final Type SCREEN;
        public static final /* synthetic */ Type[] a;

        static {
            Type type = new Type("CARTESIAN", 0);
            CARTESIAN = type;
            Type type2 = new Type("SCREEN", 1);
            SCREEN = type2;
            Type type3 = new Type("PATH", 2);
            PATH = type3;
            a = new Type[]{type, type2, type3};
        }

        public static Type valueOf(String str) {
            return (Type) Enum.valueOf(Type.class, str);
        }

        public static Type[] values() {
            return (Type[]) a.clone();
        }
    }

    public KeyPositions(int i, String... strArr) {
        this.d = null;
        this.a = strArr;
        int[] iArr = new int[i];
        this.d = iArr;
        float length = 100.0f / (iArr.length + 1);
        int i2 = 0;
        while (true) {
            int[] iArr2 = this.d;
            if (i2 >= iArr2.length) {
                return;
            }
            iArr2[i2] = (int) ((i2 * length) + length);
            i2++;
        }
    }

    public int[] getFrames() {
        return this.d;
    }

    public float[] getPercentHeight() {
        return this.f;
    }

    public float[] getPercentWidth() {
        return this.e;
    }

    public float[] getPercentX() {
        return this.g;
    }

    public float[] getPercentY() {
        return this.h;
    }

    public Type getPositionType() {
        return this.c;
    }

    public String[] getTarget() {
        return this.a;
    }

    public String getTransitionEasing() {
        return this.b;
    }

    public void setFrames(int... iArr) {
        this.d = iArr;
    }

    public void setPercentHeight(float... fArr) {
        this.f = fArr;
    }

    public void setPercentWidth(float... fArr) {
        this.e = fArr;
    }

    public void setPercentX(float... fArr) {
        this.g = fArr;
    }

    public void setPercentY(float... fArr) {
        this.h = fArr;
    }

    public void setPositionType(Type type) {
        this.c = type;
    }

    public void setTransitionEasing(String str) {
        this.b = str;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append("KeyPositions:{\n");
        append(sb, TypedValues.AttributesType.S_TARGET, this.a);
        sb.append("frame:");
        sb.append(Arrays.toString(this.d));
        sb.append(",\n");
        if (this.c != null) {
            sb.append("type:'");
            sb.append(this.c);
            sb.append("',\n");
        }
        append(sb, "easing", this.b);
        append(sb, "percentX", this.g);
        append(sb, "percentX", this.h);
        append(sb, "percentWidth", this.e);
        append(sb, "percentHeight", this.f);
        sb.append("},\n");
        return sb.toString();
    }
}
