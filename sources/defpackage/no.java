package defpackage;

import com.google.common.collect.ImmutableList;
import com.google.common.collect.ImmutableMap;
import com.google.common.collect.ImmutableSet;
import com.google.common.collect.d;
import java.util.ArrayList;
import java.util.Objects;
import java.util.function.BinaryOperator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class no implements BinaryOperator {
    public final /* synthetic */ byte a;

    public /* synthetic */ no(byte b) {
        this.a = b;
    }

    @Override // java.util.function.BiFunction
    public final Object apply(Object obj, Object obj2) {
        switch (this.a) {
            case 0:
                d dVar = (d) obj;
                dVar.getClass();
                ArrayList arrayList = ((d) obj2).a;
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj3 = arrayList.get(i);
                    i++;
                    ri1 ri1Var = (ri1) obj3;
                    if (ri1Var.a.equals(ri1Var.b)) {
                        jj1.h(nr2.h("range must not be empty, but was %s", ri1Var));
                        return null;
                    }
                    dVar.a.add(ri1Var);
                }
                return dVar;
            case 1:
                ImmutableList.Builder builder = (ImmutableList.Builder) obj;
                ImmutableList.Builder builder2 = (ImmutableList.Builder) obj2;
                builder.getClass();
                builder.addAll(builder2.a, builder2.b);
                return builder;
            case 2:
                ImmutableSet.Builder builder3 = (ImmutableSet.Builder) obj;
                ImmutableSet.Builder builder4 = (ImmutableSet.Builder) obj2;
                if (builder3.d != null) {
                    for (int i2 = 0; i2 < builder4.b; i2++) {
                        Object obj4 = builder4.a[i2];
                        Objects.requireNonNull(obj4);
                        builder3.add(obj4);
                    }
                } else {
                    builder3.addAll(builder4.a, builder4.b);
                }
                return builder3;
            default:
                ImmutableMap.Builder builder5 = (ImmutableMap.Builder) obj;
                ImmutableMap.Builder builder6 = (ImmutableMap.Builder) obj2;
                builder5.getClass();
                builder6.getClass();
                builder5.a(builder5.c + builder6.c);
                System.arraycopy(builder6.b, 0, builder5.b, builder5.c * 2, builder6.c * 2);
                builder5.c += builder6.c;
                return builder5;
        }
    }
}
