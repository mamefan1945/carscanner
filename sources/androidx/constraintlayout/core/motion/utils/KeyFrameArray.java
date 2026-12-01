package androidx.constraintlayout.core.motion.utils;

import androidx.constraintlayout.core.motion.CustomAttribute;
import androidx.constraintlayout.core.motion.CustomVariable;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KeyFrameArray {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class CustomArray {
        public final int[] a = new int[101];
        public final CustomAttribute[] b = new CustomAttribute[101];
        public int c;

        public CustomArray() {
            clear();
        }

        public void append(int i, CustomAttribute customAttribute) {
            CustomAttribute[] customAttributeArr = this.b;
            if (customAttributeArr[i] != null) {
                remove(i);
            }
            customAttributeArr[i] = customAttribute;
            int i2 = this.c;
            this.c = i2 + 1;
            int[] iArr = this.a;
            iArr[i2] = i;
            Arrays.sort(iArr);
        }

        public void clear() {
            Arrays.fill(this.a, 999);
            Arrays.fill(this.b, (Object) null);
            this.c = 0;
        }

        public void dump() {
            System.out.println("V: " + Arrays.toString(Arrays.copyOf(this.a, this.c)));
            System.out.print("K: [");
            int i = 0;
            while (i < this.c) {
                System.out.print((i == 0 ? "" : ", ") + valueAt(i));
                i++;
            }
            System.out.println("]");
        }

        public int keyAt(int i) {
            return this.a[i];
        }

        public void remove(int i) {
            this.b[i] = null;
            int i2 = 0;
            int i3 = 0;
            while (true) {
                int i4 = this.c;
                if (i2 >= i4) {
                    this.c = i4 - 1;
                    return;
                }
                int[] iArr = this.a;
                if (i == iArr[i2]) {
                    iArr[i2] = 999;
                    i3++;
                }
                if (i2 != i3) {
                    iArr[i2] = iArr[i3];
                }
                i3++;
                i2++;
            }
        }

        public int size() {
            return this.c;
        }

        public CustomAttribute valueAt(int i) {
            return this.b[this.a[i]];
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class CustomVar {
        public final int[] a = new int[101];
        public final CustomVariable[] b = new CustomVariable[101];
        public int c;

        public CustomVar() {
            clear();
        }

        public void append(int i, CustomVariable customVariable) {
            CustomVariable[] customVariableArr = this.b;
            if (customVariableArr[i] != null) {
                remove(i);
            }
            customVariableArr[i] = customVariable;
            int i2 = this.c;
            this.c = i2 + 1;
            int[] iArr = this.a;
            iArr[i2] = i;
            Arrays.sort(iArr);
        }

        public void clear() {
            Arrays.fill(this.a, 999);
            Arrays.fill(this.b, (Object) null);
            this.c = 0;
        }

        public void dump() {
            System.out.println("V: " + Arrays.toString(Arrays.copyOf(this.a, this.c)));
            System.out.print("K: [");
            int i = 0;
            while (i < this.c) {
                System.out.print((i == 0 ? "" : ", ") + valueAt(i));
                i++;
            }
            System.out.println("]");
        }

        public int keyAt(int i) {
            return this.a[i];
        }

        public void remove(int i) {
            this.b[i] = null;
            int i2 = 0;
            int i3 = 0;
            while (true) {
                int i4 = this.c;
                if (i2 >= i4) {
                    this.c = i4 - 1;
                    return;
                }
                int[] iArr = this.a;
                if (i == iArr[i2]) {
                    iArr[i2] = 999;
                    i3++;
                }
                if (i2 != i3) {
                    iArr[i2] = iArr[i3];
                }
                i3++;
                i2++;
            }
        }

        public int size() {
            return this.c;
        }

        public CustomVariable valueAt(int i) {
            return this.b[this.a[i]];
        }
    }
}
