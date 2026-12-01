package defpackage;

import java.io.File;
import java.io.FileInputStream;
import java.io.InputStream;
import java.io.SequenceInputStream;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Collections;
import java.util.TreeMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d23 extends z13 {
    public final wu2 a;
    public final long b;
    public final long c;

    public d23(wu2 wu2Var, long j, long j2) {
        this.a = wu2Var;
        long jC = c(j);
        this.b = jC;
        this.c = c(jC + j2);
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$PrimitiveArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public final InputStream a(long j, long j2) {
        long jC = c(this.b);
        long jC2 = c(j2 + jC) - jC;
        wu2 wu2Var = this.a;
        TreeMap treeMap = wu2Var.a;
        if (jC < 0 || jC2 < 0) {
            throw new t13("Invalid input parameters " + jC + ", " + jC2);
        }
        long j3 = jC + jC2;
        if (j3 > wu2Var.a()) {
            throw new t13("Trying to access archive out of bounds. Archive ends at: " + wu2Var.a() + ". Tried accessing: " + j3);
        }
        Long l = (Long) treeMap.floorKey(Long.valueOf(jC));
        Long l2 = (Long) treeMap.floorKey(Long.valueOf(j3));
        if (l.equals(l2)) {
            return new ru2(wu2Var.c(jC, l), jC2);
        }
        ArrayList arrayList = new ArrayList();
        arrayList.add(wu2Var.c(jC, l));
        Collection collectionValues = treeMap.subMap(l, false, l2, false).values();
        if (!collectionValues.isEmpty()) {
            arrayList.add(new x53(Collections.enumeration(collectionValues)));
        }
        arrayList.add(new ru2(new FileInputStream((File) treeMap.get(l2)), jC2 - (l2.longValue() - jC)));
        return new SequenceInputStream(Collections.enumeration(arrayList));
    }

    public final long c(long j) {
        if (j < 0) {
            return 0L;
        }
        wu2 wu2Var = this.a;
        return j > wu2Var.a() ? wu2Var.a() : j;
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
    }
}
