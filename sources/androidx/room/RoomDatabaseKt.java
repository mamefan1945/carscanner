package androidx.room;

import androidx.room.migration.AutoMigrationSpec;
import androidx.room.migration.Migration;
import androidx.room.util.DBUtil;
import defpackage.b2;
import defpackage.d72;
import defpackage.gj;
import defpackage.gm1;
import defpackage.h42;
import defpackage.hm1;
import defpackage.jj1;
import defpackage.km1;
import defpackage.lm1;
import defpackage.my1;
import defpackage.nm1;
import defpackage.oh;
import defpackage.p5;
import defpackage.pl0;
import defpackage.qt;
import defpackage.qv;
import java.util.Arrays;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.RejectedExecutionException;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlin.reflect.KClass;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: loaded from: classes.dex */
public final class RoomDatabaseKt {
    public static final <R> Object compatTransactionCoroutineExecute(RoomDatabase roomDatabase, Function1<? super Continuation<? super R>, ? extends Object> function1, Continuation<? super R> continuation) {
        if (roomDatabase.inCompatibilityMode() && roomDatabase.a() && roomDatabase.inTransaction()) {
            return function1.invoke(continuation);
        }
        return continuation.getContext().get(nm1.INSTANCE) == null ? function1.invoke(continuation) : withTransactionContext(roomDatabase, function1, continuation);
    }

    public static final Flow<Set<String>> invalidationTrackerFlow(RoomDatabase roomDatabase, String[] strArr, boolean z) {
        roomDatabase.getClass();
        strArr.getClass();
        return roomDatabase.getInvalidationTracker().createFlow((String[]) Arrays.copyOf(strArr, strArr.length), z);
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final <R> Object useReaderConnection(RoomDatabase roomDatabase, Function2<? super Transactor, ? super Continuation<? super R>, ? extends Object> function2, Continuation<? super R> continuation) throws Throwable {
        gm1 gm1Var;
        if (continuation instanceof gm1) {
            gm1Var = (gm1) continuation;
            int i = gm1Var.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                gm1Var.g = i - Integer.MIN_VALUE;
            } else {
                gm1Var = new gm1(continuation);
            }
        } else {
            gm1Var = new gm1(continuation);
        }
        Object coroutineContext = gm1Var.f;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = gm1Var.g;
        byte b = 0;
        Continuation continuation2 = null;
        if (i2 == 0) {
            d72.y(coroutineContext);
            gm1Var.d = roomDatabase;
            gm1Var.e = function2;
            gm1Var.g = 1;
            coroutineContext = DBUtil.getCoroutineContext(roomDatabase, false, gm1Var);
            if (coroutineContext != qtVar) {
            }
        }
        if (i2 != 1) {
            if (i2 == 2) {
                d72.y(coroutineContext);
                return coroutineContext;
            }
            my1.k("call to 'resume' before 'invoke' with coroutine");
            return null;
        }
        function2 = gm1Var.e;
        roomDatabase = gm1Var.d;
        d72.y(coroutineContext);
        CoroutineContext coroutineContextPlus = ((CoroutineContext) coroutineContext).plus(nm1.INSTANCE);
        hm1 hm1Var = new hm1(roomDatabase, function2, continuation2, b);
        gm1Var.d = null;
        gm1Var.e = null;
        gm1Var.g = 2;
        Object objB = oh.b(coroutineContextPlus, hm1Var, gm1Var);
        return objB == qtVar ? qtVar : objB;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Code restructure failed: missing block: B:20:0x0063, code lost:
    
        if (r8 == r1) goto L21;
     */
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public static final <R> java.lang.Object useWriterConnection(androidx.room.RoomDatabase r6, kotlin.jvm.functions.Function2<? super androidx.room.Transactor, ? super kotlin.coroutines.Continuation<? super R>, ? extends java.lang.Object> r7, kotlin.coroutines.Continuation<? super R> r8) throws java.lang.Throwable {
        /*
            boolean r0 = r8 instanceof defpackage.im1
            if (r0 == 0) goto L13
            r0 = r8
            im1 r0 = (defpackage.im1) r0
            int r1 = r0.g
            r2 = -2147483648(0xffffffff80000000, float:-0.0)
            r3 = r1 & r2
            if (r3 == 0) goto L13
            int r1 = r1 - r2
            r0.g = r1
            goto L18
        L13:
            im1 r0 = new im1
            r0.<init>(r8)
        L18:
            java.lang.Object r8 = r0.f
            qt r1 = defpackage.qt.COROUTINE_SUSPENDED
            int r2 = r0.g
            r3 = 0
            r4 = 2
            r5 = 1
            if (r2 == 0) goto L3b
            if (r2 == r5) goto L33
            if (r2 != r4) goto L2d
            androidx.room.RoomDatabase r6 = r0.d
            defpackage.d72.y(r8)
            goto L66
        L2d:
            java.lang.String r6 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r6)
            return r3
        L33:
            kotlin.jvm.functions.Function2 r7 = r0.e
            androidx.room.RoomDatabase r6 = r0.d
            defpackage.d72.y(r8)
            goto L4c
        L3b:
            defpackage.d72.y(r8)
            r0.d = r6
            r0.e = r7
            r0.g = r5
            r8 = 0
            java.lang.Object r8 = androidx.room.util.DBUtil.getCoroutineContext(r6, r8, r0)
            if (r8 != r1) goto L4c
            goto L65
        L4c:
            kotlin.coroutines.CoroutineContext r8 = (kotlin.coroutines.CoroutineContext) r8
            nm1 r2 = defpackage.nm1.INSTANCE
            kotlin.coroutines.CoroutineContext r8 = r8.plus(r2)
            hm1 r2 = new hm1
            r2.<init>(r6, r7, r3, r5)
            r0.d = r6
            r0.e = r3
            r0.g = r4
            java.lang.Object r8 = defpackage.oh.b(r8, r2, r0)
            if (r8 != r1) goto L66
        L65:
            return r1
        L66:
            androidx.room.InvalidationTracker r6 = r6.getInvalidationTracker()
            r6.refreshAsync()
            return r8
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.room.RoomDatabaseKt.useWriterConnection(androidx.room.RoomDatabase, kotlin.jvm.functions.Function2, kotlin.coroutines.Continuation):java.lang.Object");
    }

    public static final void validateAutoMigrations(RoomDatabase roomDatabase, DatabaseConfiguration databaseConfiguration) {
        roomDatabase.getClass();
        databaseConfiguration.getClass();
        LinkedHashMap linkedHashMap = new LinkedHashMap();
        Set<KClass<? extends AutoMigrationSpec>> requiredAutoMigrationSpecClasses = roomDatabase.getRequiredAutoMigrationSpecClasses();
        int size = databaseConfiguration.autoMigrationSpecs.size();
        boolean[] zArr = new boolean[size];
        Iterator<KClass<? extends AutoMigrationSpec>> it = requiredAutoMigrationSpecClasses.iterator();
        while (true) {
            int i = -1;
            if (!it.hasNext()) {
                int size2 = databaseConfiguration.autoMigrationSpecs.size() - 1;
                if (size2 >= 0) {
                    while (true) {
                        int i2 = size2 - 1;
                        if (size2 >= size || !zArr[size2]) {
                            jj1.h("Unexpected auto migration specs found. Annotate AutoMigrationSpec implementation with @ProvidedAutoMigrationSpec annotation or remove this spec from the builder.");
                            return;
                        } else if (i2 < 0) {
                            break;
                        } else {
                            size2 = i2;
                        }
                    }
                }
                for (Migration migration : roomDatabase.createAutoMigrations(linkedHashMap)) {
                    if (!databaseConfiguration.migrationContainer.contains(migration.startVersion, migration.endVersion)) {
                        databaseConfiguration.migrationContainer.addMigration(migration);
                    }
                }
                return;
            }
            KClass<? extends AutoMigrationSpec> next = it.next();
            int size3 = databaseConfiguration.autoMigrationSpecs.size() - 1;
            if (size3 >= 0) {
                while (true) {
                    int i3 = size3 - 1;
                    if (next.isInstance(databaseConfiguration.autoMigrationSpecs.get(size3))) {
                        zArr[size3] = true;
                        i = size3;
                        break;
                    } else if (i3 < 0) {
                        break;
                    } else {
                        size3 = i3;
                    }
                }
            }
            if (i < 0) {
                jj1.l(next.getQualifiedName(), "A required auto migration spec (", ") is missing in the database configuration.");
                return;
            }
            linkedHashMap.put(next, databaseConfiguration.autoMigrationSpecs.get(i));
        }
    }

    public static final void validateMigrationsNotRequired(Set<Integer> set, Set<Integer> set2) {
        set.getClass();
        set2.getClass();
        if (set.isEmpty()) {
            return;
        }
        Iterator<Integer> it = set.iterator();
        while (it.hasNext()) {
            int iIntValue = it.next().intValue();
            if (set2.contains(Integer.valueOf(iIntValue))) {
                p5.i(b2.j(iIntValue, "Inconsistency detected. A Migration was supplied to addMigration() that has a start or end version equal to a start version supplied to fallbackToDestructiveMigrationFrom(). Start version is: "));
                return;
            }
        }
    }

    public static final void validateTypeConverters(RoomDatabase roomDatabase, DatabaseConfiguration databaseConfiguration) {
        roomDatabase.getClass();
        databaseConfiguration.getClass();
        Map<KClass<?>, List<KClass<?>>> requiredTypeConverterClasses = roomDatabase.getRequiredTypeConverterClasses();
        boolean[] zArr = new boolean[databaseConfiguration.typeConverters.size()];
        for (Map.Entry<KClass<?>, List<KClass<?>>> entry : requiredTypeConverterClasses.entrySet()) {
            KClass<?> key = entry.getKey();
            for (KClass<?> kClass : entry.getValue()) {
                int size = databaseConfiguration.typeConverters.size() - 1;
                if (size < 0) {
                    size = -1;
                    break;
                }
                while (true) {
                    int i = size - 1;
                    if (kClass.isInstance(databaseConfiguration.typeConverters.get(size))) {
                        zArr[size] = true;
                        break;
                    } else {
                        if (i < 0) {
                            size = -1;
                            break;
                        }
                        size = i;
                    }
                }
                if (size < 0) {
                    jj1.j("A required type converter (", kClass.getQualifiedName(), ") for ", key.getQualifiedName(), " is missing in the database configuration.");
                    return;
                }
                Object obj = databaseConfiguration.typeConverters.get(size);
                kClass.getClass();
                obj.getClass();
                roomDatabase.l.put(kClass, obj);
            }
        }
        int size2 = databaseConfiguration.typeConverters.size() - 1;
        if (size2 < 0) {
            return;
        }
        while (true) {
            int i2 = size2 - 1;
            if (!zArr[size2]) {
                jj1.g(databaseConfiguration.typeConverters.get(size2), "Unexpected type converter ", ". Annotate TypeConverter class with @ProvidedTypeConverter annotation or remove this converter from the builder.");
                return;
            } else if (i2 < 0) {
                return;
            } else {
                size2 = i2;
            }
        }
    }

    public static final <R> Object withTransaction(RoomDatabase roomDatabase, Function1<? super Continuation<? super R>, ? extends Object> function1, Continuation<? super R> continuation) {
        return withTransactionContext(roomDatabase, new qv(roomDatabase, function1, null, (byte) 1), continuation);
    }

    public static final <R> Object withTransactionContext(RoomDatabase roomDatabase, Function1<? super Continuation<? super R>, ? extends Object> function1, Continuation<? super R> continuation) {
        lm1 lm1Var = new lm1(function1, null);
        h42 h42Var = (h42) continuation.getContext().get(h42.Key);
        kotlin.coroutines.e eVar = h42Var != null ? h42Var.a : null;
        if (eVar != null) {
            return oh.b(eVar, lm1Var, continuation);
        }
        gj gjVar = new gj(1, pl0.v(continuation));
        gjVar.v();
        try {
            roomDatabase.getTransactionExecutor().execute(new km1(gjVar, roomDatabase, lm1Var));
        } catch (RejectedExecutionException e) {
            gjVar.q(new IllegalStateException("Unable to acquire a thread to perform the database transaction.", e));
        }
        return gjVar.u();
    }
}
