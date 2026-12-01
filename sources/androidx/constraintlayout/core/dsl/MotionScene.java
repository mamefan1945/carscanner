package androidx.constraintlayout.core.dsl;

import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionScene {
    public final ArrayList a = new ArrayList();
    public final ArrayList b = new ArrayList();

    public void addConstraintSet(ConstraintSet constraintSet) {
        this.b.add(constraintSet);
    }

    public void addTransition(Transition transition) {
        this.a.add(transition);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("{\n");
        ArrayList arrayList = this.a;
        int i = 0;
        if (!arrayList.isEmpty()) {
            sb.append("Transitions:{\n");
            int size = arrayList.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                sb.append(((Transition) obj).toString());
            }
            sb.append("},\n");
        }
        ArrayList arrayList2 = this.b;
        if (!arrayList2.isEmpty()) {
            sb.append("ConstraintSets:{\n");
            int size2 = arrayList2.size();
            while (i < size2) {
                Object obj2 = arrayList2.get(i);
                i++;
                sb.append(((ConstraintSet) obj2).toString());
            }
            sb.append("},\n");
        }
        sb.append("}\n");
        return sb.toString();
    }
}
